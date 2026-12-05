import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { agentHeaderInterceptor } from './agent-header.interceptor';
import { AgentStore } from './agent-store';

describe('Agent identity (NFR1)', () => {
  let store: AgentStore;
  let http: HttpClient;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(withInterceptors([agentHeaderInterceptor])), provideHttpClientTesting()],
    });
    store = TestBed.inject(AgentStore);
    http = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('stores the trimmed agent name in the browser', () => {
    store.setAgentName('  maria.lopez ');

    expect(store.agentName()).toBe('maria.lopez');
    expect(localStorage.getItem('northgate.agentName')).toBe('maria.lopez');
  });

  it('rejects a blank agent name', () => {
    expect(() => store.setAgentName('   ')).toThrow();
    expect(store.hasAgent()).toBe(false);
  });

  it('sends X-Agent-Name on requests to the API', () => {
    store.setAgentName('maria.lopez');

    http.post('http://localhost:5101/api/quotes', {}).subscribe();

    const request = httpMock.expectOne('http://localhost:5101/api/quotes');
    expect(request.request.headers.get('X-Agent-Name')).toBe('maria.lopez');
    request.flush({});
  });

  it('does not send the header to other servers', () => {
    store.setAgentName('maria.lopez');

    http.get('https://example.org/data').subscribe();

    const request = httpMock.expectOne('https://example.org/data');
    expect(request.request.headers.has('X-Agent-Name')).toBe(false);
    request.flush({});
  });

  it('sends no header while no agent name is set', () => {
    http.get('http://localhost:5101/api/catalogs').subscribe();

    const request = httpMock.expectOne('http://localhost:5101/api/catalogs');
    expect(request.request.headers.has('X-Agent-Name')).toBe(false);
    request.flush({});
  });
});
