import { InjectionToken } from '@angular/core';

/**
 * Base URL of the Northgate Web API. The API allows this origin through CORS (Cors:AllowedOrigins).
 * Matches the "http" launch profile of Northgate.Policies.Services.WebApi.
 */
export const API_BASE_URL = new InjectionToken<string>('API_BASE_URL', {
  providedIn: 'root',
  factory: () => 'http://localhost:5101/api',
});
