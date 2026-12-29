import { HttpErrorResponse } from '@angular/common/http';

/** Error format returned by the API (ProblemDetails, RFC 9457). */
export interface ApiProblem {
    status: number;
    title?: string;
    detail?: string;
    /** Stable identifier of the error, absent for generic ones (unknown route, server crash...). */
    code?: string;
    /** Error codes by field, only for validation errors. */
    errors?: Record<string, string[]>;
}

const MESSAGES: ReadonlyMap<string, string> = new Map([
    ['auth.invalid_credentials', 'E-mail ou mot de passe incorrect.'],
]);

const UNREACHABLE_MESSAGE = 'Impossible de joindre le serveur. Réessayez plus tard.';
const UNEXPECTED_MESSAGE = 'Une erreur est survenue. Réessayez plus tard.';

/** Returns null if the error doesn't come from the API itself (network down, proxy error...). */
export function toApiProblem(err: HttpErrorResponse): ApiProblem | null {
    const body: unknown = err.error;
    const isProblem =
        typeof body === 'object' && body !== null && 'status' in body && typeof body.status === 'number';
    return isProblem ? (body as ApiProblem) : null;
}

/** Message to display to the user for a failed API call. */
export function toErrorMessage(err: HttpErrorResponse): string {
    const problem = toApiProblem(err);
    if (problem === null) {
        return UNREACHABLE_MESSAGE;
    }
    return MESSAGES.get(problem.code ?? '') ?? UNEXPECTED_MESSAGE;
}
