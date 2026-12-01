export interface Book {
  id: string;
  title: string;
  author: string;
  isbn: string;
  publishedYear: number;
}

export type BookRequest = Omit<Book, 'id'>;

export interface BookPage {
  items: Book[];
  page: number;
  pageSize: number;
  totalCount: number;
}
