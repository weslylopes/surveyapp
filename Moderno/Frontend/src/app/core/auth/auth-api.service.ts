import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { LoginRequest, LoginResponse } from './auth.models';

@Injectable({ providedIn: 'root' })
export class AuthApiService {
  private readonly httpClient = inject(HttpClient);
  private readonly authLoginUrl = `${environment.apiBaseUrl}/api/auth/login`;

  login(payload: LoginRequest) {
    return this.httpClient.post<LoginResponse>(this.authLoginUrl, payload);
  }
}
