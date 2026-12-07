import { Component, computed, effect, inject, input, output } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { EndorseInput, Policy, Problem } from '../api';
import { calendarDate } from '../display';

@Component({ selector: 'app-endorsement-form', imports: [ReactiveFormsModule], templateUrl: './endorsement-form.html', styleUrl: './policy-change-form.css' })
export class EndorsementForm {
  readonly policy = input.required<Policy>();
  readonly businessDate = input.required<string>();
  readonly busy = input(false);
  readonly problem = input<Problem | null>(null);
  readonly submitted = output<EndorseInput>();
  readonly minimumDate = computed(() => [this.businessDate(), this.policy().startDate, ...this.policy().versions.map(v => v.effectiveDate)].sort().at(-1)!);
  readonly date = calendarDate;
  private readonly fb = inject(FormBuilder);
  private previousPolicy: { id: string; version: number } | undefined;
  readonly form = this.fb.nonNullable.group({ insuredValue: ['', [Validators.required, Validators.pattern(/^[1-9][0-9]*\.[0-9]{2}$/)]], effectiveDate: ['', Validators.required], reason: ['', [Validators.required, Validators.pattern(/\S/), Validators.maxLength(500)]] });
  constructor() {
    effect(() => {
      const policy = this.policy(), minimum = this.minimumDate();
      if (!this.previousPolicy || this.previousPolicy.id !== policy.id || this.previousPolicy.version !== policy.version)
        this.form.reset({ insuredValue: policy.insuredValue, effectiveDate: minimum, reason: '' });
      else {
        if (this.form.controls.insuredValue.pristine) this.form.controls.insuredValue.setValue(policy.insuredValue);
        if (this.form.controls.effectiveDate.pristine) this.form.controls.effectiveDate.setValue(minimum);
      }
      this.previousPolicy = { id: policy.id, version: policy.version };
    });
  }
  errors(field: string) { return this.problem()?.errors[field] ?? []; }
  invalid(field: 'insuredValue' | 'effectiveDate' | 'reason') { const control = this.form.controls[field]; return control.touched && control.invalid || this.errors(field).length > 0; }
  submit() {
    this.form.markAllAsTouched(); if (this.form.invalid || this.busy()) return;
    const value = this.form.getRawValue(); this.submitted.emit({ ...value, reason: value.reason.trim(), expectedVersion: this.policy().version });
  }
}
