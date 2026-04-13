import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { PopoverController, ToastController } from '@ionic/angular';
import { firstValueFrom } from 'rxjs';
import { FoodDonation, VolunteerTask } from '../../models/food.models';
import { AuthService } from '../../services/auth';
import { FoodService } from '../../services/food';
import { SessionService } from '../../services/session';
import { LanguageService } from '../../services/language';
import { NotificationService } from '../../services/notifications';
import { UsersService } from '../../services/users';
import { haversineKm } from '../../utils/geo';
import { NotificationsPopoverComponent } from '../../shared/notifications-popover/notifications-popover.component';

@Component({
  selector: 'app-volunteer',
  templateUrl: './volunteer.page.html',
  styleUrls: ['./volunteer.page.scss'],
  standalone: false
})
export class VolunteerPage {
  tasks: VolunteerTask[] = [];
  /** Active donations excluding rows that appear under “My assignments”. */
  pipelineFood: FoodDonation[] = [];
  currentVolunteerId: number | null = null;
  /** While POST /api/volunteer/assign/{id} is in flight for a donation. */
  assignBusyDonationId: number | null = null;
  loading = false;
  distanceToNgoKmByAssignmentId: Record<number, number> = {};
  unreadCount = 0;

  constructor(
    private readonly food: FoodService,
    private readonly session: SessionService,
    private readonly auth: AuthService,
    private readonly router: Router,
    private readonly toast: ToastController,
    private readonly language: LanguageService,
    private readonly notifications: NotificationService,
    private readonly users: UsersService,
    private readonly popover: PopoverController
  ) {}

  /** Use DidEnter so cached tab views refresh when the volunteer switches back. */
  ionViewDidEnter() {
    return this.load();
  }

  async load(event?: any) {
    const volunteerId = this.session.getUserId();
    if (!volunteerId) {
      await this.presentToast('Missing volunteer id', 'danger');
      event?.target?.complete?.();
      return;
    }

    this.currentVolunteerId = volunteerId;
    this.loading = true;
    try {
      let board: FoodDonation[] = [];
      try {
        board = await firstValueFrom(this.food.getVolunteerActiveFoodDirect(volunteerId));
      } catch {
        board = await firstValueFrom(this.food.getVolunteerPipelineFood(volunteerId));
      }

      const tasks = await firstValueFrom(this.food.getVolunteerTasks(volunteerId));
      this.tasks = tasks;
      this.pipelineFood = board.filter((d) => !this.isMyActiveAssignment(d, volunteerId));
      await this.refreshDistances();
      await this.refreshUnread();
    } catch (e: any) {
      await this.presentToast(e?.message ?? 'Failed to load tasks', 'danger');
      this.tasks = [];
      this.pipelineFood = [];
    } finally {
      this.loading = false;
      event?.target?.complete?.();
    }
  }

  private isMyActiveAssignment(d: FoodDonation, volunteerId: number): boolean {
    const s = (d.status ?? '').trim().toLowerCase();
    return d.assignedVolunteerId === volunteerId && (s === 'assigned' || s === 'picked');
  }

  donationStatusClass(status: string | undefined): string {
    const s = (status ?? 'Posted').toLowerCase();
    return `vol-pipeline__status vol-pipeline__status--${s}`;
  }

  donationStatusKey(status: string | undefined): string {
    const s = status ?? 'Posted';
    return `STATUS.${s}`;
  }

  showAssignedToOther(d: FoodDonation): boolean {
    const vid = this.currentVolunteerId;
    if (vid == null || d.assignedVolunteerId == null) {
      return false;
    }
    return d.assignedVolunteerId !== vid;
  }

  canTakeDelivery(d: FoodDonation): boolean {
    const s = (d.status ?? '').trim().toLowerCase();
    if (s !== 'accepted') {
      return false;
    }
    if (d.assignedVolunteerId != null && d.assignedVolunteerId > 0) {
      return false;
    }
    return !!d.acceptedByNgoId;
  }

  async takeDelivery(d: FoodDonation) {
    const volunteerId = this.session.getUserId();
    if (!volunteerId || !d.acceptedByNgoId) {
      return;
    }

    this.assignBusyDonationId = d.id;
    try {
      await firstValueFrom(
        this.food.assignVolunteer(d.id, {
          mode: 'Manual',
          volunteerUserId: volunteerId,
          assignedByUserId: d.acceptedByNgoId
        })
      );
      await this.presentToast(
        this.language.current === 'mr' ? 'तुम्हाला नियुक्त केले' : 'You are assigned to this delivery',
        'success'
      );
      await this.load();
    } catch (e: any) {
      await this.presentToast(e?.message ?? 'Assign failed', 'danger');
    } finally {
      this.assignBusyDonationId = null;
    }
  }

  async picked(task: VolunteerTask) {
    const volunteerId = this.session.getUserId();
    if (!volunteerId) {
      return;
    }

    try {
      await firstValueFrom(
        this.food.updateVolunteerStatusPut(task.foodDonationId, {
          foodDonationId: task.foodDonationId,
          status: 'Picked',
          volunteerUserId: volunteerId
        })
      );
      await this.presentToast('Marked as Picked', 'success');
      await this.load();
    } catch (e: any) {
      await this.presentToast(e?.message ?? 'Update failed', 'danger');
    }
  }

  async delivered(task: VolunteerTask) {
    const volunteerId = this.session.getUserId();
    if (!volunteerId) {
      return;
    }

    try {
      await firstValueFrom(
        this.food.updateVolunteerStatus({
          foodDonationId: task.foodDonationId,
          status: 'Delivered',
          volunteerUserId: volunteerId
        })
      );
      await this.presentToast('Marked as Delivered', 'success');
      await this.load();
    } catch (e: any) {
      await this.presentToast(e?.message ?? 'Update failed', 'danger');
    }
  }

  async logout() {
    this.auth.logout();
    await this.router.navigateByUrl('/login');
  }

  toggleLanguage() {
    this.language.toggle();
  }

  languageLabel() {
    return this.language.current === 'mr' ? 'EN' : 'MR';
  }

  async openNotifications(ev: Event) {
    const userId = this.session.getUserId();
    if (!userId) {
      return;
    }

    const items = await firstValueFrom(this.notifications.list(userId));
    const pop = await this.popover.create({
      event: ev,
      component: NotificationsPopoverComponent,
      componentProps: { userId, notifications: items }
    });

    await pop.present();
    const res = await pop.onDidDismiss();
    if (res.data?.refreshed) {
      await this.refreshUnread();
    }
  }

  private async refreshDistances() {
    this.distanceToNgoKmByAssignmentId = {};
    try {
      const me = await firstValueFrom(this.users.getMyLocation());
      for (const t of this.tasks) {
        if (t.ngoLatitude == null || t.ngoLongitude == null) {
          continue;
        }
        this.distanceToNgoKmByAssignmentId[t.assignmentId] = haversineKm(
          me.latitude,
          me.longitude,
          Number(t.ngoLatitude),
          Number(t.ngoLongitude)
        );
      }
    } catch {
      // ignore
    }
  }

  private async refreshUnread() {
    const userId = this.session.getUserId();
    if (!userId) {
      this.unreadCount = 0;
      return;
    }

    try {
      this.unreadCount = await firstValueFrom(this.notifications.unreadCount(userId));
    } catch {
      this.unreadCount = 0;
    }
  }

  private async presentToast(message: string, color: string) {
    const t = await this.toast.create({ message, duration: 2200, color, position: 'top' });
    await t.present();
  }

  isTaskStatus(task: VolunteerTask, expected: 'assigned' | 'picked'): boolean {
    const s = (task.status ?? '').trim().toLowerCase();
    return s === expected;
  }
}
