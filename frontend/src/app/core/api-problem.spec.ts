import { HttpErrorResponse } from '@angular/common/http';
import { toApiProblem, toErrorMessage } from './api-problem';

describe('api-problem', () => {
  const unreachable = 'Impossible de joindre le serveur. Réessayez plus tard.';

  it('should translate a known error code', () => {
    const body = { status: 401, title: 'Unauthorized', code: 'auth.invalid_credentials' };
    const err = new HttpErrorResponse({ status: 401, error: body });
    expect(toApiProblem(err)).toEqual(body);
    expect(toErrorMessage(err)).toBe('E-mail ou mot de passe incorrect.');
  });

  it('should use a generic message for a problem without a known code', () => {
    const err = new HttpErrorResponse({ status: 500, error: { status: 500 } });
    expect(toErrorMessage(err)).toBe('Une erreur est survenue. Réessayez plus tard.');
  });

  it('should report an unreachable server when the network fails', () => {
    const err = new HttpErrorResponse({ status: 0, error: new ProgressEvent('error') });
    expect(toApiProblem(err)).toBeNull();
    expect(toErrorMessage(err)).toBe(unreachable);
  });

  it('should report an unreachable server when the proxy answers instead of the API', () => {
    expect(toErrorMessage(new HttpErrorResponse({ status: 500, error: null }))).toBe(unreachable);
    expect(toErrorMessage(new HttpErrorResponse({ status: 502, error: '<html>' }))).toBe(unreachable);
  });
});
