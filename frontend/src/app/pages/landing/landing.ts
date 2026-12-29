import { Component, signal } from '@angular/core';
import { Login } from '../login/login';
import { Register } from '../register/register';

@Component({
  imports: [Login, Register],
  selector: 'app-landing',
  styleUrl: './landing.css',
  templateUrl: './landing.html',
})
export class Landing {
    mode = signal<'login' | 'register'>('login');

    samples = [
        { latin: 'Aslema', ar: 'عسلامة', meaning: 'Bonjour' },
        { latin: 'Labes?', ar: 'لاباس؟', meaning: 'Ça va ?' },
        { latin: 'Behi', ar: 'باهي', meaning: "D'accord" },
    ];
}
