import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from './api';
import { AnalyticsDashboard } from '../models/analytics.models';

@Injectable({
  providedIn: 'root',
})
export class AnalyticsService {
  constructor(private readonly api: ApiService) {}

  getDashboard(): Observable<AnalyticsDashboard> {
    return this.api.get<AnalyticsDashboard>('/api/analytics/dashboard');
  }
}
