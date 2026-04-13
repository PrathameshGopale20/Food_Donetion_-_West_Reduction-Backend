import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { PopoverController, ToastController } from '@ionic/angular';
import { firstValueFrom } from 'rxjs';
import { FoodDonation, NgoRecommendation } from '../../models/food.models';
import { AuthService } from '../../services/auth';
import { FoodService } from '../../services/food';
import { SessionService } from '../../services/session';
import { LanguageService } from '../../services/language';
import { NotificationService } from '../../services/notifications';
import { UsersService } from '../../services/users';
import { haversineKm } from '../../utils/geo';
import { NotificationsPopoverComponent } from '../../shared/notifications-popover/notifications-popover.component';

@Component({
  selector: 'app-ngo',
  templateUrl: './ngo.page.html',
  styleUrls: ['./ngo.page.scss'],
  standalone: false
})
export class NgoPage {
  items: FoodDonation[] = [];
  acceptedItems: FoodDonation[] = [];
  recommendations = new Map<number, NgoRecommendation>();
  loading = false;
  distanceKmByDonationId: Record<number, number> = {};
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

  ionViewWillEnter() {
    return this.load();
  }

  async load(event?: any) {
    this.loading = true;
    try {
      const ngoUserId = this.session.getUserId();
      this.items = await firstValueFrom(this.food.listAvailableFood());
      if (ngoUserId) {
        this.acceptedItems = await firstValueFrom(this.food.getAcceptedByNgo(ngoUserId));
      } else {
        this.acceptedItems = [];
      }

      await this.refreshDistances();
      await this.refreshUnread();
    } catch (e: any) {
      await this.presentToast(e?.message ?? 'Failed to load food', 'danger');
    } finally {
      this.loading = false;
      event?.target?.complete?.();
    }
  }

  async recommend(id: number) {
    try {
      const rec = await firstValueFrom(this.food.getRecommendedNgo(id));
      this.recommendations.set(id, rec);
    } catch (e: any) {
      await this.presentToast(e?.message ?? 'Recommendation failed', 'danger');
    }
  }

  canAssignVolunteerAuto(f: FoodDonation): boolean {
    const s = (f.status ?? '').trim().toLowerCase();
    return s === 'accepted' && (f.assignedVolunteerId == null || f.assignedVolunteerId === 0);
  }

  async assignVolunteerAuto(f: FoodDonation) {
    const ngoUserId = this.session.getUserId();
    if (!ngoUserId) {
      await this.presentToast('Missing NGO user id', 'danger');
      return;
    }

    try {
      await firstValueFrom(
        this.food.assignVolunteerByBody({
          foodDonationId: f.id,
          mode: 'Auto',
          assignedByUserId: ngoUserId
        })
      );
      await this.presentToast('Volunteer assigned', 'success');
      await this.load();
    } catch (e: any) {
      await this.presentToast(e?.message ?? 'Assign failed', 'danger');
    }
  }

  async accept(donationId: number) {
    const ngoUserId = this.session.getUserId();
    if (!ngoUserId) {
      await this.presentToast('Missing NGO user id', 'danger');
      return;
    }

    try {
      await firstValueFrom(this.food.acceptFood({ donationId, ngoUserId }));
      await this.presentToast('Accepted', 'success');
      await this.load();
    } catch (e: any) {
      await this.presentToast(e?.message ?? 'Accept failed', 'danger');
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
    this.distanceKmByDonationId = {};
    try {
      const me = await firstValueFrom(this.users.getMyLocation());
      if (!me?.latitude && me?.latitude !== 0) {
        return;
      }

      for (const f of this.items) {
        this.distanceKmByDonationId[f.id] = haversineKm(me.latitude, me.longitude, f.latitude, f.longitude);
      }
    } catch {
      // ignore distance if location not set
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
}
