import { Component, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatTableModule } from '@angular/material/table';
import { BookPage } from '../../models/book';
import { AuthService } from '../../services/auth.service';
import { BooksService } from '../../services/books.service';

const PAGE_SIZE = 10;
const BOOK_COLUMNS = ['title', 'author', 'isbn', 'publishedYear'];

@Component({
  selector: 'app-book-list',
  imports: [MatButtonModule, MatPaginatorModule, MatProgressBarModule, MatTableModule],
  templateUrl: './book-list.component.html',
  styleUrl: './book-list.component.scss',
})
export class BookListComponent {
  private readonly booksService = inject(BooksService);
  protected readonly auth = inject(AuthService);

  protected readonly pageSize = PAGE_SIZE;
  protected readonly columns = BOOK_COLUMNS;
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
}
