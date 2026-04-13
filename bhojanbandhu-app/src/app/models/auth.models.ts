export type UserRole = 'Donor' | 'NGO' | 'Volunteer' | 'Admin';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  fullName: string;
  email: string;
  password: string;
  role: UserRole;
}

export interface AuthResponse {
  token: string;
  role: string;
  userId: number;
}
