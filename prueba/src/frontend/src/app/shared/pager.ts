import { Component, input, output } from '@angular/core';

/** Previous / next paging for search results (R06: page 1, pageSize 10 by default). */
@Component({
  selector: 'app-pager',
  template: `
    @if (totalCount() > 0) {
      <nav class="pager" aria-label="Pagination">
        <button type="button" class="btn btn-secondary" [disabled]="page() <= 1" (click)="pageChange.emit(page() - 1)">
          Previous
        </button>
        <span class="muted">Page {{ page() }} of {{ totalPages() }}, {{ totalCount() }} {{ totalCount() === 1 ? 'result' : 'results' }}</span>
        <button
          type="button"
          class="btn btn-secondary"
          [disabled]="page() >= totalPages()"
          (click)="pageChange.emit(page() + 1)"
        >
          Next
        </button>
      </nav>
    }
  `,
  styles: `
    .pager { display: flex; align-items: center; justify-content: space-between; gap: 1rem; margin-top: 1rem; }
  `,
})
export class Pager {
  readonly page = input.required<number>();
  readonly totalPages = input.required<number>();
  readonly totalCount = input.required<number>();
  readonly pageChange = output<number>();
}
