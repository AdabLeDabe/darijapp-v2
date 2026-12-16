import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs'

export interface LoginResponse {
    accessToken: string;
    accessTokenExpiresAt: string;
    refreshToken: string;
    refreshTokenExpiresAt: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
    private http = inject(HttpClient);

    login(email: string, password: string): Observable<LoginResponse> {
        return this.http
            .post<LoginResponse>('/api/auth/login', {email, password})
            .pipe(tap(tokens => this.saveTokens(tokens)))
    }

    isLoggedIn(): boolean {
        return localStorage.getItem('accessToken') !== null;
    }

    private saveTokens(tokens: LoginResponse) {
        localStorage.setItem('accessToken', tokens.accessToken);
        localStorage.setItem('refreshToken', tokens.refreshToken);
    }
}