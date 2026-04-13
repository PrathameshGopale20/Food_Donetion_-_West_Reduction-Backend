import { Component } from '@angular/core';
import { ToastController } from '@ionic/angular';
import { firstValueFrom } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import { AdminDashboardResponse } from '../../models/admin.models';
import { AdminService } from '../../services/admin';
import { AdminFiltersService } from '../../services/admin-filters.service';

@Component({
  selector: 'app-admin-tracking',
  templateUrl: './admin-tracking.page.html',
  styleUrls: ['./admin-tracking.page.scss'],
  standalone: false
})
export class AdminTrackingPage {
  dashboard: AdminDashboardResponse | null = null;
  loading = false;

  constructor(
    private readonly adminService: AdminService,
    private readonly adminFilters: AdminFiltersService,
    private readonly toast: ToastController,
    private readonly translate: TranslateService
  ) {}

  async ionViewDidEnter() {
    await this.load();
  }

  async load(event?: { target?: { complete?: () => void } }) {
    this.loading = true;
    try {
      const filters = this.adminFilters.getFilters();
      this.dashboard = await firstValueFrom(this.adminService.getDashboard(filters));
    } catch (e: any) {
      await this.presentToast(e?.message ?? this.translate.instant('ADMIN.LOAD_FAILED'), 'danger');
      this.dashboard = null;
    } finally {
      this.loading = false;
      event?.target?.complete?.();
    }
  }

  private async presentToast(message: string, color: string) {
    const t = await this.toast.create({ message, duration: 2200, color, position: 'top' });
    await t.present();
  }
}
