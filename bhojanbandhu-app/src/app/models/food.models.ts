export interface FoodDonation {
  id: number;
  foodName: string;
  quantityKg: number;
  foodType: string;
  locationAddress: string;
  latitude: number;
  longitude: number;
  status: string;
  expiresAtUtc: string;
  urgencyLevel: string;
  acceptedByNgoId?: number | null;
  acceptedAtUtc?: string | null;
  createdAtUtc?: string;
  acceptedNgoName?: string | null;
  donorName?: string | null;
  assignedVolunteerId?: number | null;
}

export interface AddFoodRequest {
  foodName: string;
  quantityKg: number;
  foodType: string;
  locationAddress: string;
  latitude: number;
  longitude: number;
  currentTemperatureCelsius: number;
}

export interface NgoRecommendation {
  ngoUserId: number;
  ngoName: string;
  distanceKm: number;
  remainingCapacityKg: number;
  matchScore: number;
  reason: string;
}

export interface AcceptFoodRequest {
  donationId: number;
  ngoUserId: number;
}

export interface AssignVolunteerRequest {
  foodDonationId?: number;
  mode: 'Auto' | 'Manual';
  volunteerUserId?: number | null;
  assignedByUserId?: number | null;
}

export interface UpdateDeliveryStatusRequest {
  foodDonationId?: number;
  status: 'Picked' | 'Delivered';
  volunteerUserId?: number | null;
}

export interface VolunteerTask {
  assignmentId: number;
  foodDonationId: number;
  foodName: string;
  quantityKg: number;
  foodType: string;
  locationAddress: string;
  status: string;
  expiresAtUtc: string;
  urgencyLevel: string;
  latitude: number;
  longitude: number;
  acceptedNgoId?: number | null;
  acceptedNgoName?: string | null;
  ngoLatitude?: number | null;
  ngoLongitude?: number | null;
}
