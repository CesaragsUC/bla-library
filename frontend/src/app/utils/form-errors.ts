import { HttpErrorResponse } from '@angular/common/http';
import { AbstractControl, FormGroup } from '@angular/forms';

// Puts each validation message from the API under its field. The API names the fields like the form ("title").
export function showApiErrors(form: FormGroup, error: HttpErrorResponse): void {
  const errors: Record<string, string[]> = error.error?.errors ?? {};
  for (const [field, messages] of Object.entries(errors)) {
    form.get(field)?.setErrors({ api: messages[0] });
  }
}

// The screen only checks that a field is filled; every other rule comes from the API.
export function errorMessage(control: AbstractControl): string {
  return control.hasError('required') ? 'This field is required' : (control.getError('api') ?? '');
}
