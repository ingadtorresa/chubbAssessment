import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-not-found',
  imports: [RouterLink],
  template: `
    <h1>Page not found</h1>
    <p>The page you asked for does not exist. <a routerLink="/policies">Go to the policy search</a>.</p>
  `,
})
export class NotFound {}
