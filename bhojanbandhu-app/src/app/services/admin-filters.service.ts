import { Injectable } from '@angular/core';
import { AdminDashboardFilters } from '../models/admin.models';

const STORAGE_KEY = 'bb_admin_dash_filters';

@Injectable({
  providedIn: 'root'
})
export class AdminFiltersService {
  private filters: AdminDashboardFilters = {};

  constructor() {
    this.loadFromStorage();
  }

  getFilters(): AdminDashboardFilters {
    return { ...this.filters };
  }

  setFilters(f: AdminDashboardFilters): void {
    this.filters = { ...f };
    try {
      sessionStorage.setItem(STORAGE_KEY, JSON.stringify(this.filters));
    } catch {
      /* ignore */
    }
  }

  clearFilters(): void {
    this.filters = {};
    try {
      sessionStorage.removeItem(STORAGE_KEY);
    } catch {
      /* ignore */
    }
  }

  private loadFromStorage(): void {
    try {
      const raw = sessionStorage.getItem(STORAGE_KEY);
      if (raw) {
        this.filters = JSON.parse(raw) as AdminDashboardFilters;
      }
    } catch {
      this.filters = {};
    }
  }
}
