import { Routes } from '@angular/router';
import { adminGuard, authGuard, guestGuard } from './guards/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () => import('./pages/login/login.component').then((m) => m.LoginComponent),
  },
  {
    path: 'register',
    canActivate: [guestGuard],
    loadComponent: () =>
      import('./pages/register/register.component').then((m) => m.RegisterComponent),
  },
  {
    path: 'books',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./pages/book-list/book-list.component').then((m) => m.BookListComponent),
  },
  {
    path: 'books/new',
    canActivate: [authGuard, adminGuard],
    loadComponent: () =>
      import('./pages/book-form/book-form.component').then((m) => m.BookFormComponent),
  },
  {
    path: 'books/:id/edit',
    canActivate: [authGuard, adminGuard],
    loadComponent: () =>
      import('./pages/book-form/book-form.component').then((m) => m.BookFormComponent),
  },
  { path: '**', redirectTo: 'books' },
];
