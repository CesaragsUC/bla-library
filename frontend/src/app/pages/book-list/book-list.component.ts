import { Component, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatTableModule } from '@angular/material/table';
import { RouterLink } from '@angular/router';
import { filter, switchMap } from 'rxjs';
import { ConfirmDialogComponent } from '../../components/confirm-dialog/confirm-dialog.component';
import { Book, BookPage } from '../../models/book';
import { AuthService } from '../../services/auth.service';
import { BooksService } from '../../services/books.service';

const PAGE_SIZE = 10;
const BOOK_COLUMNS = ['title', 'author', 'isbn', 'publishedYear'];

@Component({
  selector: 'app-book-list',
  imports: [
    RouterLink,
    MatButtonModule,
    MatIconModule,
    MatPaginatorModule,
    MatProgressBarModule,
    MatTableModule,
  ],
  templateUrl: './book-list.component.html',
  styleUrl: './book-list.component.scss',
})
export class BookListComponent {
  private readonly booksService = inject(BooksService);
  private readonly dialog = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);
  protected readonly auth = inject(AuthService);

  protected readonly pageSize = PAGE_SIZE;
  protected readonly columns = this.auth.isAdmin() ? [...BOOK_COLUMNS, 'actions'] : BOOK_COLUMNS;
  protected readonly bookPage = signal<BookPage | null>(null);
  protected readonly pageIndex = signal(0);
  protected readonly loading = signal(false);
  protected readonly failed = signal(false);

  constructor() {
    this.load();
  }

  protected load(): void {
    this.loading.set(true);
    this.failed.set(false);
    this.booksService.getPage(this.pageIndex() + 1, PAGE_SIZE).subscribe({
      next: (bookPage) => {
        this.bookPage.set(bookPage);
        this.loading.set(false);
      },
      error: () => {
        this.failed.set(true);
        this.loading.set(false);
      },
    });
  }

  protected changePage(event: PageEvent): void {
    this.pageIndex.set(event.pageIndex);
    this.load();
  }

  protected deleteBook(book: Book): void {
    this.dialog
      .open(ConfirmDialogComponent, { data: `Delete '${book.title}'? This can't be undone.` })
      .afterClosed()
      .pipe(
        filter(Boolean),
        switchMap(() => this.booksService.delete(book.id)),
      )
      .subscribe({
        next: () => {
          // Deleting the only book of a page goes back one page instead of showing an empty one.
          if (this.bookPage()?.items.length === 1 && this.pageIndex() > 0) {
            this.pageIndex.update((index) => index - 1);
          }
          this.snackBar.open('Book deleted', 'OK');
          this.load();
        },
        error: () => this.snackBar.open('Could not delete the book. Try again.', 'OK'),
      });
  }
}
