import { Routes } from '@angular/router';
import { Home } from './pages/home/home';
import { Landing } from './pages/landing/landing';
import { authGuard, guestGuard } from './core/auth.guard';

export const routes: Routes = [
    { path: 'landing', component: Landing, canActivate: [guestGuard] },
    { path: '', component: Home, canActivate: [authGuard] },
    { path: '**', redirectTo: ''}
];
