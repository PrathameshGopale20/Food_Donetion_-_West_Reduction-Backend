import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { IonicModule } from '@ionic/angular';

import { AdminDashboardPageRoutingModule } from './admin-dashboard-routing.module';
import { AdminShellPage } from './admin-shell.page';
import { AdminOverviewPage } from './admin-overview.page';
import { AdminUrgentPage } from './admin-urgent.page';
import { AdminTrackingPage } from './admin-tracking.page';
import { SharedModule } from '../../shared/shared.module';

@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    RouterModule,
    IonicModule,
    SharedModule,
    AdminDashboardPageRoutingModule
  ],
  declarations: [AdminShellPage, AdminOverviewPage, AdminUrgentPage, AdminTrackingPage]
})
export class AdminDashboardPageModule {}
