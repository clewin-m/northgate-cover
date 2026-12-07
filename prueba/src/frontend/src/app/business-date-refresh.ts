import { DestroyRef, Injectable, inject } from '@angular/core';
import { Subject } from 'rxjs';
import { Context } from './api';

@Injectable({ providedIn: 'root' })
export class BusinessDateRefresh {
  private readonly destroyRef = inject(DestroyRef);
  private midnightTimer: ReturnType<typeof setTimeout> | undefined;
  private readonly requests = new Subject<void>();
  readonly requested = this.requests.asObservable();
  private readonly resume = () => { if (!document.hidden) this.requests.next(); };

  constructor() {
    window.addEventListener('focus', this.resume);
    document.addEventListener('visibilitychange', this.resume);
    this.destroyRef.onDestroy(() => {
      clearTimeout(this.midnightTimer);
      window.removeEventListener('focus', this.resume);
      document.removeEventListener('visibilitychange', this.resume);
      this.requests.complete();
    });
  }

  arm(context: Context) {
    clearTimeout(this.midnightTimer);
    // Use server time, independent of the browser's local time zone or clock offset.
    const nextMidnight = Date.parse(`${context.businessDate}T00:00:00Z`) + 86_400_000;
    const remaining = nextMidnight - Date.parse(context.serverTime);
    this.midnightTimer = setTimeout(() => this.requests.next(), Math.max(1_000, remaining + 250));
  }
}
