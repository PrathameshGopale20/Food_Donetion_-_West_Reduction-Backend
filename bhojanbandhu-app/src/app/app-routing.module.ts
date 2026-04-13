import { NgModule } from '@angular/core';
import { PreloadAllModules, RouterModule, Routes } from '@angular/router';
import { authGuard } from './guards/auth-guard';
import { roleGuard } from './guards/role-guard';

const routes: Routes = [
  {
    path: 'login',
    loadChildren: () => import('./pages/login/login.module').then( m => m.LoginPageModule)
  },
  {
    path: 'donor',
    loadChildren: () => import('./pages/donor/donor.module').then( m => m.DonorPageModule),
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Donor'] }
  },
  {
    path: 'ngo',
    loadChildren: () => import('./pages/ngo/ngo.module').then( m => m.NgoPageModule),
    canActivate: [authGuard, roleGuard],
    data: { roles: ['NGO'] }
  },
  {
    path: 'volunteer',
    loadChildren: () => import('./pages/volunteer/volunteer.module').then( m => m.VolunteerPageModule),
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Volunteer'] }
  },
  {
    path: 'dashboard',
    loadChildren: () => import('./pages/dashboard/dashboard.module').then( m => m.DashboardPageModule),
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Donor', 'NGO', 'Volunteer', 'Admin'] }
  },
  {
    path: 'admin-dashboard',
    loadChildren: () => import('./pages/admin-dashboard/admin-dashboard.module').then( m => m.AdminDashboardPageModule),
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Admin'] }
  },
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },
];

@NgModule({
  imports: [
    RouterModule.forRoot(routes, { preloadingStrategy: PreloadAllModules })
  ],
  exports: [RouterModule]
})
export class AppRoutingModule { }
