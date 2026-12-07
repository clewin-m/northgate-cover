import { Component, computed, effect, inject, input, output } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CancelInput, Policy, Problem } from '../api';
import { calendarDate } from '../display';

@Component({ selector: 'app-cancellation-form', imports: [ReactiveFormsModule], templateUrl: './cancellation-form.html', styleUrls: ['./policy-change-form.css', './cancellation-form.css'] })
export class CancellationForm {
  readonly policy = input.required<Policy>();
  readonly businessDate = input.required<string>();
  readonly busy = input(false);
  readonly problem = input<Problem | null>(null);
  readonly submitted = output<CancelInput>();
  readonly minimumDate = computed(() => [this.businessDate(), this.policy().startDate, ...this.policy().versions.map(v => v.effectiveDate)].sort().at(-1)!);
  readonly date = calendarDate;
  private readonly fb = inject(FormBuilder);
  private previousPolicy: { id: string; version: number } | undefined;
  readonly form = this.fb.nonNullable.group({ effectiveDate: ['', Validators.required], reason: ['', [Validators.required, Validators.pattern(/\S/), Validators.maxLength(500)]] });

  constructor() {
    effect(() => {
      const policy = this.policy(), minimum = this.minimumDate();
      if (!this.previousPolicy || this.previousPolicy.id !== policy.id || this.previousPolicy.version !== policy.version)
        this.form.reset({ effectiveDate: minimum, reason: '' });
      else if (this.form.controls.effectiveDate.pristine) this.form.controls.effectiveDate.setValue(minimum);
      this.previousPolicy = { id: policy.id, version: policy.version };
    });
  }
  errors(field: string) { return this.problem()?.errors[field] ?? []; }
  invalid(field: 'effectiveDate' | 'reason') { const control = this.form.controls[field]; return control.touched && control.invalid || this.errors(field).length > 0; }
  submit() {
    this.form.markAllAsTouched(); if (this.form.invalid || this.busy()) return;
    const value = this.form.getRawValue();
    this.submitted.emit({ ...value, reason: value.reason.trim(), expectedVersion: this.policy().version });
  }
}
