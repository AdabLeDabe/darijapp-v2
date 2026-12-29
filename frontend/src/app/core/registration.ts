import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { Observable } from "rxjs";

export interface RegisterResponse {
    id: string;
}

@Injectable({ providedIn: 'root' })
export class RegistrationService {
    private http = inject(HttpClient);

    register(
        displayName: string,
        email: string,
        password: string): Observable<RegisterResponse> {
            return this.http
            .post<RegisterResponse>('/api/auth/register', {displayName, email, password});
    }
}