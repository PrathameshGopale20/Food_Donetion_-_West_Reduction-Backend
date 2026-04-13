import { Component, ElementRef, OnDestroy, ViewChild } from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { ToastController } from '@ionic/angular';
import Chart from 'chart.js/auto';
import { firstValueFrom, Subscription } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import { AdminAnalyticsResponse, AdminDashboardFilters, AdminDashboardResponse } from '../../models/admin.models';
import { AdminService } from '../../services/admin';
import { AdminFiltersService } from '../../services/admin-filters.service';
import { LanguageService } from '../../services/language';

@Component({
  selector: 'app-admin-overview',
  templateUrl: './admin-overview.page.html',
  styleUrls: ['./admin-overview.page.scss'],
  standalone: false
})
export class AdminOverviewPage implements OnDestroy {
  @ViewChild('dailyDonationsChart') dailyDonationsChart?: ElementRef<HTMLCanvasElement>;
  @ViewChild('statusChart') statusChart?: ElementRef<HTMLCanvasElement>;

  readonly filterForm = this.fb.group({
    fromDateUtc: [''],
    toDateUtc: [''],
    status: [''],
    location: ['']
  });

  dashboard: AdminDashboardResponse | null = null;
  analytics: AdminAnalyticsResponse | null = null;
  loading = false;

  private barChart?: Chart;
  private pieChart?: Chart;
  private langSub?: Subscription;

  readonly statuses = ['', 'Posted', 'Accepted', 'Assigned', 'Picked', 'Delivered'];

  constructor(
    private readonly fb: FormBuilder,
    private readonly adminService: AdminService,
    private readonly adminFilters: AdminFiltersService,
    private readonly toast: ToastController,
    private readonly language: LanguageService,
    private readonly translate: TranslateService
  ) {
    this.langSub = this.translate.onLangChange.subscribe(async () => {
      await this.renderCharts();
    });
  }

  ngOnDestroy() {
    this.langSub?.unsubscribe();
  }

  async ionViewDidEnter() {
    this.patchFormFromStoredFilters();
    await this.loadData();
  }

  private patchFormFromStoredFilters(): void {
    const f = this.adminFilters.getFilters();
    this.filterForm.patchValue(
      {
        fromDateUtc: f.fromDateUtc ?? '',
        toDateUtc: f.toDateUtc ?? '',
        status: f.status ?? '',
        location: f.location ?? ''
      },
      { emitEvent: false }
    );
  }

  ionViewWillLeave() {
    this.barChart?.destroy();
    this.pieChart?.destroy();
    this.barChart = undefined;
    this.pieChart = undefined;
  }

  async applyFilters() {
    this.adminFilters.setFilters(this.buildFilters());
    await this.loadData();
  }

  async clearFilters() {
    this.filterForm.reset({
      fromDateUtc: '',
      toDateUtc: '',
      status: '',
      location: ''
    });
    this.adminFilters.clearFilters();
    await this.loadData();
  }

  statusLabel(status: string) {
    if (!status) {
      return this.translate.instant('COMMON.ALL');
    }
    const key = `STATUS.${status}`;
    const translated = this.translate.instant(key);
    return translated === key ? status : translated;
  }

  private async loadData() {
    this.loading = true;
    try {
      const filters = this.buildFilters();
      this.adminFilters.setFilters(filters);
      this.dashboard = await firstValueFrom(this.adminService.getDashboard(filters));
      this.analytics = await firstValueFrom(this.adminService.getAnalytics(filters));
      await this.renderCharts();
    } catch (error: any) {
      await this.presentToast(error?.message ?? this.translate.instant('ADMIN.LOAD_FAILED'), 'danger');
    } finally {
      this.loading = false;
    }
  }

  private buildFilters(): AdminDashboardFilters {
    const raw = this.filterForm.getRawValue();
    return {
      fromDateUtc: raw.fromDateUtc || undefined,
      toDateUtc: raw.toDateUtc || undefined,
      status: raw.status || undefined,
      location: raw.location?.trim() || undefined
    };
  }

  private async renderCharts() {
    if (!this.analytics || !this.dailyDonationsChart || !this.statusChart) {
      return;
    }

    this.barChart?.destroy();
    this.pieChart?.destroy();

    const dailyCtx = this.dailyDonationsChart.nativeElement.getContext('2d');
    if (dailyCtx) {
      this.barChart = new Chart(dailyCtx, {
        type: 'bar',
        data: {
          labels: this.analytics.dailyStats.map((x) => new Date(x.dateUtc).toLocaleDateString()),
          datasets: [
            {
              label: this.translate.instant('ADMIN.DAILY_DONATIONS'),
              data: this.analytics.dailyStats.map((x) => x.donationsCount),
              backgroundColor: '#3880ff'
            }
          ]
        },
        options: {
          responsive: true,
          maintainAspectRatio: false,
          scales: {
            y: { beginAtZero: true }
          }
        }
      });
    }

    const statusCtx = this.statusChart.nativeElement.getContext('2d');
    if (statusCtx) {
      this.pieChart = new Chart(statusCtx, {
        type: 'pie',
        data: {
          labels: [
            this.translate.instant('STATUS.Posted'),
            this.translate.instant('STATUS.Accepted'),
            this.translate.instant('STATUS.Assigned'),
            this.translate.instant('STATUS.Picked'),
            this.translate.instant('STATUS.Delivered')
          ],
          datasets: [
            {
              data: [
                this.analytics.postedCount,
                this.analytics.acceptedCount,
                this.analytics.assignedCount,
                this.analytics.pickedCount,
                this.analytics.deliveredCount
              ],
              backgroundColor: ['#92949c', '#3880ff', '#7044ff', '#ffc409', '#2dd36f']
            }
          ]
        },
        options: {
          responsive: true,
          maintainAspectRatio: false
        }
      });
    }
  }

  private async presentToast(message: string, color: string) {
    const t = await this.toast.create({ message, duration: 2200, color, position: 'top' });
    await t.present();
  }
}
