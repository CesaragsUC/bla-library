import { HttpErrorResponse, HttpStatusCode } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Observable } from 'rxjs';
import { BookRequest } from '../../models/book';
import { BooksService } from '../../services/books.service';
import { errorMessage, showApiErrors } from '../../utils/form-errors';

@Component({
  selector: 'app-book-form',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressBarModule,
  ],
  templateUrl: './book-form.component.html',
  styleUrl: './book-form.component.scss',
})
export class BookFormComponent {
  private readonly booksService = inject(BooksService);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);

  // Filled on /books/:id/edit, empty on /books/new.
  protected readonly bookId = inject(ActivatedRoute).snapshot.paramMap.get('id');
  protected readonly form = inject(NonNullableFormBuilder).group({
    title: ['', Validators.required],
    author: ['', Validators.required],
    isbn: ['', Validators.required],
    publishedYear: [null as number | null, Validators.required],
  });
  protected readonly loading = signal(false);
  protected readonly saving = signal(false);
  protected readonly errorMessage = errorMessage;

  constructor() {
    if (this.bookId) {
      this.loadBook(this.bookId);
    }
  }

  protected save(): void {
    if (this.form.invalid) {
      return;
    }

    this.saving.set(true);
    // The required validator makes sure the year is filled.
    const book = this.form.getRawValue() as BookRequest;
    const request: Observable<unknown> = this.bookId
      ? this.booksService.update(this.bookId, book)
      : this.booksService.create(book);

    request.subscribe({
      next: () => {
        this.snackBar.open('Book saved', 'OK');
        this.router.navigate(['/books']);
      },
      error: (error: HttpErrorResponse) => {
        this.saving.set(false);
        if (error.status === HttpStatusCode.Conflict) {
          this.form.controls.isbn.setErrors({ api: error.error.title });
        } else if (error.status === HttpStatusCode.BadRequest) {
          showApiErrors(this.form, error);
        } else {
          this.snackBar.open('Could not save the book. Try again.', 'OK');
        }
      },
    });
  }

  private loadBook(id: string): void {
    this.loading.set(true);
    this.booksService.getById(id).subscribe({
      next: (book) => {
        this.form.patchValue(book);
        this.loading.set(false);
      },
      error: () => {
        this.snackBar.open('Could not load the book.', 'OK');
        this.router.navigate(['/books']);
      },
    });
  }
}
