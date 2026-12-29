import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { matchFields } from '../../core/validators';
import { RegistrationService } from '../../core/registration';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { toErrorMessage } from '../../core/api-problem';
import { AuthService } from '../../core/auth';

@Component({
    imports: [ReactiveFormsModule],
    selector: 'app-register',
    templateUrl: './register.html',
    host: { class: 'auth__form' }
})
export class Register {
    private registration = inject(RegistrationService);
    private auth = inject(AuthService);
    private router = inject(Router);

    form = inject(FormBuilder).nonNullable.group({
        displayName: ['', {
            validators: [Validators.required],
            updateOn: 'submit'
        }],
        email: ['', {
            validators: [Validators.required, Validators.email],
            updateOn: 'submit'
        }],
        password: ['', Validators.required, Validators.minLength(8)],
        passwordConfirm: ['', Validators.required]
    },
        {
            validators: matchFields('password', 'passwordConfirm')
        });

    loading = signal(false);
    error = signal<string | null>(null);

    submit() {
        if (this.form.invalid) {
            this.form.markAllAsTouched();
            return;
        }
        this.loading.set(true);
        this.error.set(null);

        const { displayName, email, password } = this.form.getRawValue();
        this.registration.register(displayName, email, password).subscribe({
            next: () => this.login(email, password),
            error: (err: HttpErrorResponse) => {
                this.loading.set(false);
                this.error.set(toErrorMessage(err));
            }
        })
    }

    private login(email: string, password: string) {
        this.auth.login(email, password).subscribe({
            next: () => this.router.navigateByUrl('/'),
            error: (err: HttpErrorResponse) => {
                this.loading.set(false);
                this.error.set(toErrorMessage(err));
            }
        });
    }
}
