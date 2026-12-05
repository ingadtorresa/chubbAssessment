import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { API_BASE_URL } from '../api/api-base-url';
import { AGENT_NAME_HEADER, AgentStore } from './agent-store';

/** Adds X-Agent-Name to every request to the Northgate API (required on POST and PUT, harmless on GET). */
export const agentHeaderInterceptor: HttpInterceptorFn = (request, next) => {
  const agentName = inject(AgentStore).agentName();
  const baseUrl = inject(API_BASE_URL);

  if (!agentName || !request.url.startsWith(baseUrl)) {
    return next(request);
  }

  return next(request.clone({ setHeaders: { [AGENT_NAME_HEADER]: agentName } }));
};
