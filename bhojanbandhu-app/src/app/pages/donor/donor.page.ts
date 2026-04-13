import { Component } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { PopoverController, ToastController } from '@ionic/angular';
import { firstValueFrom } from 'rxjs';
import { FoodDonation } from '../../models/food.models';
import { FoodService } from '../../services/food';
import { SessionService } from '../../services/session';
import { AuthService } from '../../services/auth';
import { LanguageService } from '../../services/language';
import { NotificationService } from '../../services/notifications';
import { NotificationsPopoverComponent } from '../../shared/notifications-popover/notifications-popover.component';

@Component({
  selector: 'app-donor',
  templateUrl: './donor.page.html',
  styleUrls: ['./donor.page.scss'],
  standalone: false
})
export class DonorPage {
  myDonations: FoodDonation[] = [];
  listLoading = false;

  readonly form = this.fb.group({
    foodName: ['', [Validators.required]],
    quantityKg: [10, [Validators.required, Validators.min(0.1)]],
    foodType: ['Cooked', [Validators.required]],
    locationAddress: ['', [Validators.required]],
    latitude: [18.5204, [Validators.required]],
    longitude: [73.8567, [Validators.required]],
    currentTemperatureCelsius: [30, [Validators.required]]
  });

  unreadCount = 0;

  constructor(
    private readonly fb: FormBuilder,
    private readonly food: FoodService,
    private readonly session: SessionService,
    private readonly auth: AuthService,
    private readonly router: Router,
    private readonly toast: ToastController,
    private readonly language: LanguageService,
    private readonly notifications: NotificationService,
    private readonly popover: PopoverController
  ) {}

  ionViewDidEnter() {
    void this.refreshUnread();
    void this.loadMyDonations();
  }

  async loadMyDonations(event?: { target?: { complete?: () => void } }) {
    const donorId = this.session.getUserId();
    if (!donorId) {
      event?.target?.complete?.();
      return;
    }

    this.listLoading = true;
    try {
      this.myDonations = await firstValueFrom(this.food.getMyDonations(donorId));
    } catch {
      this.myDonations = [];
    } finally {
      this.listLoading = false;
      event?.target?.complete?.();
    }
  }

  statusClass(status: string | undefined): string {
    const s = (status ?? 'Posted').toLowerCase();
    return `donation-card__status donation-card__status--${s}`;
  }

  statusTranslateKey(status: string | undefined): string {
    const s = status ?? 'Posted';
    return `STATUS.${s}`;
  }

  async submit() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const donorId = this.session.getUserId();
    if (!donorId) {
      await this.presentToast('Missing user session', 'danger');
      return;
    }

    try {
      await firstValueFrom(this.food.addFood(donorId, this.form.getRawValue() as any));
      await this.presentToast('Food posted successfully', 'success');
      await this.loadMyDonations();
      this.form.reset({
        foodName: '',
        quantityKg: 10,
        foodType: 'Cooked',
        locationAddress: '',
        latitude: 18.5204,
        longitude: 73.8567,
        currentTemperatureCelsius: 30
      });
    } catch (e: any) {
      await this.presentToast(e?.message ?? 'Failed to post food', 'danger');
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
