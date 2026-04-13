export interface AdminDashboardSummary {
  totalDonations: number;
  totalDeliveries: number;
  activeNgosCount: number;
  activeVolunteersCount: number;
}

export interface AdminDashboardRow {
  donationId: number;
  foodName: string;
  quantityKg: number;
  donorName: string;
  ngoName?: string | null;
  volunteerName?: string | null;
  pickupLocation: string;
  deliveryLocation?: string | null;
  status: 'Posted' | 'Accepted' | 'Assigned' | 'Picked' | 'Delivered' | string;
  createdAtUtc: string;
  deliveredAtUtc?: string | null;
  pickupLatitude: number;
  pickupLongitude: number;
  ngoLatitude?: number | null;
  ngoLongitude?: number | null;
  urgencyLevel: string;
  donorToNgoKm?: number | null;
}

export interface AdminDashboardResponse {
  summary: AdminDashboardSummary;
  rows: AdminDashboardRow[];
}

export interface DailyAdminAnalytics {
  dateUtc: string;
  donationsCount: number;
  deliveriesCount: number;
}

export interface AdminAnalyticsResponse {
  dailyStats: DailyAdminAnalytics[];
  postedCount: number;
  acceptedCount: number;
  assignedCount: number;
  pickedCount: number;
  deliveredCount: number;
}

export interface UrgentFoodItem {
  donationId: number;
  foodName: string;
  quantityKg: number;
  location: string;
  donorName: string;
  urgencyLevel: string;
  expiresAtUtc: string;
  status: string;
}

export interface AdminDashboardFilters {
  fromDateUtc?: string;
  toDateUtc?: string;
  status?: string;
  location?: string;
}
