import { Component, Input } from '@angular/core';
import { PopoverController, ToastController } from '@ionic/angular';
import { firstValueFrom } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import { NotificationItem } from '../../models/notification.models';
import { NotificationService } from '../../services/notifications';

@Component({
  selector: 'app-notifications-popover',
  templateUrl: './notifications-popover.component.html',
  styleUrls: ['./notifications-popover.component.scss'],
  standalone: false
})
export class NotificationsPopoverComponent {
  @Input() userId!: number;
  @Input() notifications: NotificationItem[] = [];

  constructor(
    private readonly notificationsApi: NotificationService,
    private readonly popover: PopoverController,
    private readonly toast: ToastController,
    private readonly translate: TranslateService
  ) {}

  async markAllRead() {
    try {
      await firstValueFrom(this.notificationsApi.markRead(this.userId));
      await this.presentToast(this.translate.instant('NOTIFICATIONS.MARKED_READ'), 'success');
      await this.popover.dismiss({ refreshed: true });
    } catch (e: any) {
      await this.presentToast(e?.message ?? this.translate.instant('NOTIFICATIONS.MARK_READ_FAILED'), 'danger');
    }
  }

  close() {
    return this.popover.dismiss();
  }

  private async presentToast(message: string, color: string) {
    const t = await this.toast.create({ message, duration: 1600, color, position: 'top' });
    await t.present();
  }
}
