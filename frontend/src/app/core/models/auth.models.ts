export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  fullName: string;
  gender?: string | null;
  address: string;
  dateOfBirth: string;
  email: string;
  password: string;
  profilePictureUrl?: string | null;
}

export interface RefreshTokenRequest {
  refreshToken: string;
}

export interface AuthResponse {
  token: string;
  refreshToken: string;
  userId: string;
  fullName: string;
  username: string;
  email: string;
  role: string;
  score: number;
  unpaidFinesTotal: number;
  expiresAt: string;
}