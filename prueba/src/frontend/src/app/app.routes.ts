import { Routes } from '@angular/router';

// Screens from api-contract.md §6. Each screen is loaded on demand.
export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'policies' },
  {
    path: 'policies',
    title: 'Policies · Northgate Cover',
    loadComponent: () => import('./features/policies/policy-search').then((m) => m.PolicySearch),
  },
  {
    path: 'policies/:policyNumber',
    title: 'Policy · Northgate Cover',
    loadComponent: () => import('./features/policies/policy-detail').then((m) => m.PolicyDetailPage),
  },
  {
    path: 'quotes',
    title: 'Quotes · Northgate Cover',
    loadComponent: () => import('./features/quotes/quote-list').then((m) => m.QuoteList),
  },
  {
    path: 'quotes/new',
    title: 'New quote · Northgate Cover',
    loadComponent: () => import('./features/quotes/quote-new').then((m) => m.QuoteNew),
  },
  {
    path: 'quotes/:quoteNumber',
    title: 'Quote · Northgate Cover',
    loadComponent: () => import('./features/quotes/quote-detail').then((m) => m.QuoteDetailPage),
  },
  {
    path: 'review-rule',
    title: 'Review rule · Northgate Cover',
    loadComponent: () => import('./features/review-rule/review-rule-page').then((m) => m.ReviewRulePage),
  },
  {
    path: '**',
    title: 'Not found · Northgate Cover',
    loadComponent: () => import('./features/not-found').then((m) => m.NotFound),
  },
];
