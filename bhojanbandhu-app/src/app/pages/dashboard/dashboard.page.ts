import { Component, ElementRef, OnDestroy, ViewChild } from '@angular/core';
import { Router } from '@angular/router';
import { PopoverController, ToastController } from '@ionic/angular';
import Chart from 'chart.js/auto';
import { firstValueFrom, Subscription } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import { AnalyticsDashboard } from '../../models/analytics.models';
import { AnalyticsService } from '../../services/analytics';
import { AuthService } from '../../services/auth';
import { LanguageService } from '../../services/language';
import { NotificationService } from '../../services/notifications';
import { SessionService } from '../../services/session';
import { NotificationsPopoverComponent } from '../../shared/notifications-popover/notifications-popover.component';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.page.html',
  styleUrls: ['./dashboard.page.scss'],
  standalone: false
})
export class DashboardPage implements OnDestroy {
  @ViewChild('impactChart') impactChart?: ElementRef<HTMLCanvasElement>;

  data: AnalyticsDashboard | null = null;
  private chart?: Chart;
  unreadCount = 0;
  private readonly langSub: Subscription;

  constructor(
    private readonly analytics: AnalyticsService,
    private readonly auth: AuthService,
    private readonly router: Router,
    private readonly toast: ToastController,
    private readonly language: LanguageService,
    private readonly notifications: NotificationService,
    private readonly session: SessionService,
    private readonly popover: PopoverController,
    private readonly translate: TranslateService
  ) {
    this.langSub = this.translate.onLangChange.subscribe(async () => {
      if (this.data) {
        await this.renderChart();
      }
    });
  }

  ngOnDestroy() {
    this.langSub.unsubscribe();
  }

  /**
   * Chart ViewChild is not guaranteed until the view is visible — use DidEnter, not WillEnter.
   */
  async ionViewDidEnter() {
    try {
      await this.refreshUnread();
      this.data = await firstValueFrom(this.analytics.getDashboard());
      await this.renderChart();
    } catch (e: any) {
      await this.presentToast(
        e?.message ?? this.translate.instant('DASHBOARD.LOAD_FAILED'),
        'danger'
      );
    }
  }

  ionViewWillLeave() {
    this.chart?.destroy();
    this.chart = undefined;
  }

  private async renderChart() {
    if (!this.impactChart) {
      return;
    }

    // Wait until we have data
    if (!this.data) {
      return;
    }

    this.chart?.destroy();

    const ctx = this.impactChart.nativeElement.getContext('2d');
    if (!ctx) {
      return;
    }

    this.chart = new Chart(ctx, {
      type: 'bar',
      data: {
        labels: [
          this.translate.instant('DASHBOARD.CHART_FOOD_KG'),
          this.translate.instant('DASHBOARD.CHART_DELIVERIES'),
          this.translate.instant('DASHBOARD.CHART_PEOPLE')
        ],
        datasets: [
          {
            label: this.translate.instant('DASHBOARD.CHART_IMPACT'),
            data: [this.data.totalFoodSavedKg, this.data.numberOfDeliveries, this.data.peopleServedApprox],
            backgroundColor: ['#2dd36f', '#3880ff', '#ffc409']
          }
        ]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: { display: false }
        },
        scales: {
          y: { beginAtZero: true }
        }
      }
    });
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
