import { Component, inject } from '@angular/core';
import { AuthService } from '../../core/auth';
import { Router } from '@angular/router';

@Component({
    imports: [],
    selector: 'app-home',
    styleUrl: './home.css',
    templateUrl: './home.html',
})
export class Home {
    private auth = inject(AuthService);
    private router = inject(Router);

    logout() {
        this.auth.logout().subscribe({
            complete: () => this.router.navigateByUrl('/landing'),
            error: () => this.router.navigateByUrl('/landing'),
        });
    }
}
