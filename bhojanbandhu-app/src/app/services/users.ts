import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from './api';
import { UserLocation } from '../models/user-location.models';

@Injectable({
  providedIn: 'root'
})
export class UsersService {
  constructor(private readonly api: ApiService) {}

  getMyLocation(): Observable<UserLocation> {
    return this.api.get<UserLocation>('/api/users/me/location');
  }

  getUserLocation(userId: number): Observable<UserLocation> {
    return this.api.get<UserLocation>(`/api/users/${userId}/location`);
  }
}
