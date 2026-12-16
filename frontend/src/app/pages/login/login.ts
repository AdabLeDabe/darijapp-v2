import { Component, inject, signal } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../../core/auth';

@Component({
    selector: 'app-login',
    imports: [ReactiveFormsModule],
    templateUrl: './login.html'
})
export class Login {
    private auth = inject(AuthService);
    private router = inject(Router);

    form = inject(FormBuilder).nonNullable.group({
        email: ['', [Validators.required, Validators.email]],
        password: ['', Validators.required]
    });

    loading = signal(false);
    error = signal<string | null>(null);

    samples = [
        { latin: 'Aslema', ar: 'عسلامة', meaning: 'Bonjour' },
        { latin: 'Labes?', ar: 'لاباس؟', meaning: 'Ça va ?' },
        { latin: 'Behi', ar: 'باهي', meaning: "D'accord" },
    ];

    submit() {
        if (this.form.invalid) {
            this.form.markAllAsTouched();
            return;
        }
        this.loading.set(true);
        this.error.set(null);

        const { email, password } = this.form.getRawValue();
        this.auth.login(email, password).subscribe({
            next: () => this.router.navigateByUrl('/'),
            error: (err: HttpErrorResponse) => {
                this.loading.set(false);
                this.error.set(
                    err.status === 401
                    ? 'E-mail ou mot de passe incorrect.'
                    : 'Impossible de joindre le serveur. Réessayez plus tard.'
                );
            }
        });
    }
}
