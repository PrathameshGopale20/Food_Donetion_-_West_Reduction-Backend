import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { PopoverController, ToastController } from '@ionic/angular';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../services/auth';
import { LanguageService } from '../../services/language';
import { NotificationService } from '../../services/notifications';
import { SessionService } from '../../services/session';
import { NotificationsPopoverComponent } from '../../shared/notifications-popover/notifications-popover.component';

@Component({
  selector: 'app-admin-shell',
  templateUrl: './admin-shell.page.html',
  styleUrls: ['./admin-shell.page.scss'],
  standalone: false
})
export class AdminShellPage {
  unreadCount = 0;

  constructor(
    private readonly auth: AuthService,
    private readonly router: Router,
    private readonly toast: ToastController,
    private readonly language: LanguageService,
    private readonly notifications: NotificationService,
    private readonly session: SessionService,
    private readonly popover: PopoverController
  ) {}

  ionViewDidEnter() {
    return this.refreshUnread();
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
}
