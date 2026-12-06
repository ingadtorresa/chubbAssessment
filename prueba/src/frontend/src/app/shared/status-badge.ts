import { Component, computed, input } from '@angular/core';
import { PolicyStatus, QuoteStatus } from '../core/api/models';

interface StatusInfo {
  label: string;
  tone: 'info' | 'success' | 'neutral' | 'danger' | 'warning';
  description: string;
}

/** What every status means for the agent (spec: requirements.md §2, AC-05.6). */
export const QUOTE_STATUS_INFO: Readonly<Record<QuoteStatus, StatusInfo>> = {
  PendingReview: {
    label: 'Pending review',
    tone: 'warning',
    description: 'The insured value requires an underwriting review. Another agent must approve it before it can be issued.',
  },
  ReadyToIssue: {
    label: 'Ready to issue',
    tone: 'info',
    description: 'The quote can be issued as a policy while it is valid and its start date has not passed.',
  },
  Issued: {
    label: 'Issued',
    tone: 'success',
    description: 'A policy was issued from this quote.',
  },
  Rejected: {
    label: 'Rejected',
    tone: 'danger',
    description: 'The quote was rejected in review and cannot be issued.',
  },
  Expired: {
    label: 'Expired',
    tone: 'neutral',
    description: 'The 30-day validity has ended. Create a new quote.',
  },
};

export const POLICY_STATUS_INFO: Readonly<Record<PolicyStatus, StatusInfo>> = {
  Active: {
    label: 'Active',
    tone: 'success',
    description: 'In force, or will be in force from its start date. It can be endorsed or cancelled.',
  },
  Cancelled: {
    label: 'Cancelled',
    tone: 'danger',
    description: 'The policy was cancelled. Cover ends on the cancellation effective date. No further changes are allowed.',
  },
  Expired: {
    label: 'Expired',
    tone: 'neutral',
    description: 'The policy term has ended. No further changes are allowed.',
  },
};

/** Coloured status badge with a tooltip that explains the status (shown on hover and on keyboard focus). */
@Component({
  selector: 'app-status-badge',
  template: `
    <span
      class="badge badge-{{ info().tone }}"
      tabindex="0"
      [attr.aria-label]="info().label + ': ' + info().description"
    >
      <span class="dot" aria-hidden="true"></span>{{ info().label }}
      <span class="tooltip" role="tooltip">{{ info().description }}</span>
    </span>
  `,
  styleUrl: './status-badge.scss',
})
export class StatusBadge {
  readonly kind = input.required<'quote' | 'policy'>();
  readonly status = input.required<string>();

  protected readonly info = computed<StatusInfo>(() => {
    const table: Record<string, StatusInfo> = this.kind() === 'quote' ? QUOTE_STATUS_INFO : POLICY_STATUS_INFO;
    return table[this.status()] ?? { label: this.status(), tone: 'neutral', description: '' };
  });
}
