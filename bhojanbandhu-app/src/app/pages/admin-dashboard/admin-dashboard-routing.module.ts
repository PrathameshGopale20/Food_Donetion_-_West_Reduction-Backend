import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AdminShellPage } from './admin-shell.page';
import { AdminOverviewPage } from './admin-overview.page';
import { AdminUrgentPage } from './admin-urgent.page';
import { AdminTrackingPage } from './admin-tracking.page';

const routes: Routes = [
  {
    path: '',
    component: AdminShellPage,
    children: [
      { path: '', redirectTo: 'overview', pathMatch: 'full' },
      { path: 'overview', component: AdminOverviewPage },
      { path: 'urgent', component: AdminUrgentPage },
      { path: 'tracking', component: AdminTrackingPage }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AdminDashboardPageRoutingModule {}
