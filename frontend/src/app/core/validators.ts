import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

// Vérifie que deux champs du groupe ont la même valeur
export function matchFields(field: string, confirmField: string): ValidatorFn {
    return (group: AbstractControl): ValidationErrors | null => {
        const value = group.get(field)?.value;
        const confirm = group.get(confirmField)?.value;
        return value === confirm ? null : { fieldsMismatch: true };
    };
}