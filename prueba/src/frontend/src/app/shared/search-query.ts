import { ParamMap } from '@angular/router';
import { SearchQuery } from '../core/api/models';

export const DEFAULT_PAGE_SIZE = 10;

/**
 * Reads search filters from the URL query string, so the back button and shared links keep the search.
 * A missing `status` uses the screen's default; an empty `status` means "all statuses".
 */
export function readSearchQuery<TStatus extends string>(
  params: ParamMap,
  defaultStatus: TStatus | '' = '',
): Required<SearchQuery<TStatus>> {
  const page = Number(params.get('page'));
  return {
    search: params.get('search') ?? '',
    status: params.has('status') ? (params.get('status') as TStatus | '') : defaultStatus,
    page: Number.isInteger(page) && page > 0 ? page : 1,
    pageSize: DEFAULT_PAGE_SIZE,
  };
}
