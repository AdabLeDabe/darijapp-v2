import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { matchFields } from '../../core/validators';

@Component({
    imports: [ReactiveFormsModule],
    selector: 'app-register',
    templateUrl: './register.html',
    host: { class: 'auth__form' }
})
export class Register {
    form = inject(FormBuilder).nonNullable.group({
        displayName: ['', {
            validators: [Validators.required],
            updateOn: 'submit'
        }],
        email: ['', {
            validators: [Validators.required, Validators.email],
            updateOn: 'submit'
        }],
        password: ['', Validators.required],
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

        
    }
}
