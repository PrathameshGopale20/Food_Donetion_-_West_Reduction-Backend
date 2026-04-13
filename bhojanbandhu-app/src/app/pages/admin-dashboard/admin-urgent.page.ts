import { Component } from '@angular/core';
import { ToastController } from '@ionic/angular';
import { firstValueFrom } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import { AdminDashboardResponse, UrgentFoodItem } from '../../models/admin.models';
import { AdminService } from '../../services/admin';
import { AdminFiltersService } from '../../services/admin-filters.service';

@Component({
  selector: 'app-admin-urgent',
  templateUrl: './admin-urgent.page.html',
  styleUrls: ['./admin-urgent.page.scss'],
  standalone: false
})
export class AdminUrgentPage {
  urgentFood: UrgentFoodItem[] = [];
  loading = false;
  /** Summary counts from same filter context (optional context line). */
  summary: AdminDashboardResponse['summary'] | null = null;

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
      const [urgent, dash] = await Promise.all([
        firstValueFrom(this.adminService.getUrgentFood(filters)),
        firstValueFrom(this.adminService.getDashboard(filters))
      ]);
      this.urgentFood = urgent;
      this.summary = dash.summary;
    } catch (e: any) {
      await this.presentToast(e?.message ?? this.translate.instant('ADMIN.LOAD_FAILED'), 'danger');
      this.urgentFood = [];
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
