import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Book, BookPage, BookRequest } from '../models/book';

@Injectable({ providedIn: 'root' })
export class BooksService {
  private readonly http = inject(HttpClient);
  private readonly booksUrl = `${environment.apiUrl}/books`;

  getPage(page: number, pageSize: number): Observable<BookPage> {
    return this.http.get<BookPage>(this.booksUrl, { params: { page, pageSize } });
  }

  getById(id: string): Observable<Book> {
    return this.http.get<Book>(`${this.booksUrl}/${id}`);
  }

  create(book: BookRequest): Observable<Book> {
    return this.http.post<Book>(this.booksUrl, book);
  }

  update(id: string, book: BookRequest): Observable<void> {
    return this.http.put<void>(`${this.booksUrl}/${id}`, book);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.booksUrl}/${id}`);
  }
}
