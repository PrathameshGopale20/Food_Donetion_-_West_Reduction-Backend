import { Injectable } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiService } from './api';
import {
  AdminAnalyticsResponse,
  AdminDashboardFilters,
  AdminDashboardResponse,
  UrgentFoodItem
} from '../models/admin.models';

@Injectable({
  providedIn: 'root'
})
export class AdminService {
  constructor(private readonly api: ApiService) {}

  getDashboard(filters: AdminDashboardFilters): Observable<AdminDashboardResponse> {
    return this.api.get<AdminDashboardResponse>('/api/admin/dashboard', this.toParams(filters));
  }

  getAnalytics(filters: AdminDashboardFilters): Observable<AdminAnalyticsResponse> {
    return this.api.get<AdminAnalyticsResponse>('/api/admin/analytics', this.toParams(filters));
  }

  getUrgentFood(filters: AdminDashboardFilters): Observable<UrgentFoodItem[]> {
    return this.api.get<UrgentFoodItem[]>('/api/admin/urgent-food', this.toParams(filters));
  }

  private toParams(filters: AdminDashboardFilters): HttpParams {
    let params = new HttpParams();

    if (filters.fromDateUtc) {
      params = params.set('fromDateUtc', filters.fromDateUtc);
    }

    if (filters.toDateUtc) {
      params = params.set('toDateUtc', filters.toDateUtc);
    }

    if (filters.status) {
      params = params.set('status', filters.status);
    }

    if (filters.location) {
      params = params.set('location', filters.location);
    }

    return params;
  }
}
