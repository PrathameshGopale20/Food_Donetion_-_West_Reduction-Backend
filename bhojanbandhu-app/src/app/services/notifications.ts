import { Injectable } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { ApiService } from './api';
import { NotificationItem } from '../models/notification.models';

@Injectable({
  providedIn: 'root'
})
export class NotificationService {
  constructor(private readonly api: ApiService) {}

  list(userId: number): Observable<NotificationItem[]> {
    return this.api.get<NotificationItem[]>(`/api/notifications/${userId}`);
  }

  unreadCount(userId: number): Observable<number> {
    return this.list(userId).pipe(map(items => items.filter(x => !x.isRead).length));
  }

  markRead(userId: number): Observable<void> {
    const params = new HttpParams().set('userId', String(userId));
    return this.api.post<void>('/api/notifications/mark-read', {}, params);
  }
}
