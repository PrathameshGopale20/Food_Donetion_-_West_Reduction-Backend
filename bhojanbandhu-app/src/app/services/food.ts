import { Injectable } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiService } from './api';
import {
  AcceptFoodRequest,
  AddFoodRequest,
  AssignVolunteerRequest,
  FoodDonation,
  NgoRecommendation,
  UpdateDeliveryStatusRequest,
  VolunteerTask
} from '../models/food.models';

/** Maps Swagger "Volunteer" group: tasks, active-food, assign×2, status PUT, update-status POST. */
@Injectable({
  providedIn: 'root',
})
export class FoodService {
  constructor(private readonly api: ApiService) {}

  addFood(donorUserId: number, body: AddFoodRequest): Observable<FoodDonation> {
    const params = new HttpParams().set('donorUserId', String(donorUserId));
    return this.api.post<FoodDonation>('/api/food/add', body, params);
  }

  listAvailableFood(): Observable<FoodDonation[]> {
    return this.api.get<FoodDonation[]>('/api/food/list');
  }

  getMyDonations(donorUserId: number): Observable<FoodDonation[]> {
    return this.api.get<FoodDonation[]>(`/api/food/my-donations/${donorUserId}`);
  }

  getAcceptedByNgo(ngoId: number): Observable<FoodDonation[]> {
    return this.api.get<FoodDonation[]>(`/api/food/accepted-by-ngo/${ngoId}`);
  }

  getRecommendedNgo(donationId: number): Observable<NgoRecommendation> {
    return this.api.get<NgoRecommendation>(`/api/food/${donationId}/recommended-ngo`);
  }

  acceptFood(req: AcceptFoodRequest): Observable<{ message: string }> {
    return this.api.post<{ message: string }>('/api/food/accept', req);
  }

  updateStatus(donationId: number, body: UpdateDeliveryStatusRequest): Observable<{ message: string }> {
    const params = new HttpParams().set('donationId', String(donationId));
    return this.api.post<{ message: string }>('/api/food/update-status', body, params);
  }

  getVolunteerTasks(volunteerUserId: number): Observable<VolunteerTask[]> {
    return this.api.get<VolunteerTask[]>(`/api/volunteer/tasks/${volunteerUserId}`);
  }

  /** GET /api/volunteer/active-food/{volunteerUserId} */
  getVolunteerActiveFoodDirect(volunteerUserId: number): Observable<FoodDonation[]> {
    return this.api.get<FoodDonation[]>(`/api/volunteer/active-food/${volunteerUserId}`);
  }

  /** Fallback board: GET /api/food/volunteer-pipeline/{volunteerUserId} */
  getVolunteerPipelineFood(volunteerUserId: number): Observable<FoodDonation[]> {
    return this.api.get<FoodDonation[]>(`/api/food/volunteer-pipeline/${volunteerUserId}`);
  }

  /** POST /api/volunteer/assign/{donationId} */
  assignVolunteer(donationId: number, body: AssignVolunteerRequest): Observable<{ message: string }> {
    return this.api.post<{ message: string }>(`/api/volunteer/assign/${donationId}`, body);
  }

  /** POST /api/volunteer/assign */
  assignVolunteerByBody(body: AssignVolunteerRequest): Observable<{ message: string }> {
    return this.api.post<{ message: string }>(`/api/volunteer/assign`, body);
  }

  /** PUT /api/volunteer/status/{donationId} */
  updateVolunteerStatusPut(donationId: number, body: UpdateDeliveryStatusRequest): Observable<{ message: string }> {
    const payload: UpdateDeliveryStatusRequest = {
      ...body,
      foodDonationId: donationId
    };
    return this.api.put<{ message: string }>(`/api/volunteer/status/${donationId}`, payload);
  }

  /** POST /api/volunteer/update-status */
  updateVolunteerStatus(body: UpdateDeliveryStatusRequest): Observable<{ message: string }> {
    return this.api.post<{ message: string }>('/api/volunteer/update-status', body);
  }
}
