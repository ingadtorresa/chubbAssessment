# Northgate Cover — User manual

This manual is for the **agents** who quote, issue and manage small business policies with Northgate Cover. It explains each screen and the everyday tasks, step by step. To install and start the application, see [How to run](../README.md#how-to-run-the-tests) in the README.

The examples use a restaurant called *La Bella* in Spain. All amounts are in euros (EUR).

## Contents

1. [Before you start](#1-before-you-start)
2. [The screens at a glance](#2-the-screens-at-a-glance)
3. [Create a quote](#3-create-a-quote)
4. [Review a quote](#4-review-a-quote)
5. [Issue a policy](#5-issue-a-policy)
6. [Find a policy or a quote](#6-find-a-policy-or-a-quote)
7. [Read a policy and its history](#7-read-a-policy-and-its-history)
8. [Change the insured value (endorsement)](#8-change-the-insured-value-endorsement)
9. [Cancel a policy](#9-cancel-a-policy)
10. [View or change the review rule](#10-view-or-change-the-review-rule)
11. [What the statuses mean](#11-what-the-statuses-mean)
12. [Dates and jurisdictions](#12-dates-and-jurisdictions)
13. [Messages and what to do](#13-messages-and-what-to-do)
14. [Questions agents ask](#14-questions-agents-ask)

---

## 1. Before you start

Open the application in your browser (by default http://localhost:4200).

**Enter your agent name.** The first time, the application asks *"Who is working?"*. Type your agent name, for example `maria.lopez`, and select **Continue**.

- Your name is recorded with everything you do: quotes, reviews, policies, endorsements, cancellations and rule changes.
- It stays in this browser until you change it. The top bar shows *Working as maria.lopez*.
- To work under another name, select **Change** in the top bar.

> There is no password in this version. Use your own agent name: it is what the history shows as "who".

## 2. The screens at a glance

| Menu | What you do there |
|---|---|
| **Policies** | Search policies by number or business name and filter by status. This is the start page. |
| **Quotes** | See quotes. It opens on the quotes **waiting for review**, the reviewers' work queue. |
| **New quote** | Price a business and create a quote. |
| **Review rule** | See which quotes need a review, the history of that rule, and change it. |

From a list, select a row to open the quote or the policy. The line at the top of a detail page (for example *Policies / NGC-2026-000001*) takes you back to the list.

## 3. Create a quote

1. Select **New quote**.
2. Fill in:

   | Field | Notes |
   |---|---|
   | Business name | 2 to 200 characters. |
   | Business type | Office, Retail shop, Restaurant or Workshop. The rate per 1,000 insured is shown next to each type. |
   | Jurisdiction | Where the risk is. It decides the dates (see [section 12](#12-dates-and-jurisdictions)), not the currency or the rates. |
   | Insured value (EUR) | Between 10,000.00 and 2,000,000.00. |
   | Start date | From today in the jurisdiction up to 60 days ahead. Select the jurisdiction first. |

3. Select **Get quote**. The quote opens with the message *"Quote created."*

The quote shows the **annual premium**, the proposed term (one year from the start date), and the date until which it is **valid (30 days)**.

**How the premium is calculated** (also shown on the right of the form):

- Insured value ÷ 1,000 × the rate of the business type.
- +10 % when the insured value is above 500,000.00.
- Rounded up to the cent, and never below 150.00 a year.

*Example:* Restaurant (rate 3.40) insured for 600,000.00 → 600 × 3.40 = 2,040.00, +10 % = **2,244.00**.

If the quote needs an underwriting review, its status is **Pending review** and the page lists why (for example *"Restaurant with insured value above 500,000.00"*). Otherwise it is **Ready to issue**.

## 4. Review a quote

A quote needs a review when the rule in force says so (by default: any business above 1,000,000.00, or a restaurant or workshop above 500,000.00).

**Another agent must review it.** You cannot review a quote you created: the page shows *"You created this quote. A different agent must review it."*

1. Open **Quotes**. The list opens on *Pending review*.
2. Open the quote and read the reasons under **Underwriting review**.
3. Write a **review comment** (required): what you checked and why you decide.
4. Select **Approve** or **Reject**.

- Approved → *"Quote approved. It can now be issued."* The status becomes **Ready to issue**.
- Rejected → *"Quote rejected."* It can no longer be issued.

The decision, the reviewer, the time and the comment stay on the quote.

## 5. Issue a policy

1. Open a quote in status **Ready to issue**.
2. Select **Issue policy** (top right). It is disabled for any other status.
3. The new policy opens with *"Policy NGC-2026-000001 issued from quote Q-000001."*

The policy takes the quote's business, jurisdiction, insured value, term and premium. The first entry of its premium ledger is the issue.

A quote cannot be issued when:

- it has **expired** (more than 30 days old) → create a new quote;
- its **start date has passed** → create a new quote with a current start date (Northgate does not give cover backwards in time);
- it is **pending review** or was **rejected**;
- it was **already issued** → open the policy with **View policy**.

## 6. Find a policy or a quote

On **Policies** (or **Quotes**):

1. Type part of the **number** or of the **business name**: `bella`, `NGC-2026`, `Q-0000`… Upper or lower case does not matter.
2. Choose a **status**, or *All statuses*.
3. Select **Search**.

Results show the newest first, 10 per page. Use **Previous** and **Next** to move between pages. The search is kept in the page address, so the browser's back button and a copied link return to the same results.

## 7. Read a policy and its history

The policy page shows:

- **Status** (hover over it or focus it with the keyboard for an explanation).
- **Term**, **jurisdiction** and today's date there, current **insured value** and **annual premium in force**, who issued it and from which quote.
- **Premium ledger**: every charge and refund in the order it was recorded, with
  - the **effective** date,
  - the **movement** (issue, endorsement or cancellation), the version it belongs to, and **why** (the reason entered),
  - **who** recorded it and **when** (in your local time),
  - the **amount** (+ charge, − refund),
  - the running **balance**. The last line, **Net premium**, is what the customer owes for the policy overall.
- **Versions**: the insured value and annual premium of each version, from the issue onwards.

Nothing in the history can be edited or deleted. Every change adds a new entry.

## 8. Change the insured value (endorsement)

Only an **Active** policy can be endorsed.

1. Open the policy and select **Endorse insured value**.
2. Fill in:
   - **New insured value**: different from the current one, within 10,000.00 – 2,000,000.00.
   - **Effective date**: the form shows the allowed range. It cannot be before today in the jurisdiction, outside the term, or before the latest change.
   - **Reason**: required; it is recorded as the "why".
3. Select **Record endorsement**.

The message shows the premium movement, for example *"Endorsement recorded. Premium movement: -€884.00."* The amount is the difference between the new and the old annual premium, **prorated** for the days left from the effective date to the end of the term (both days included).

*Example:* lowering La Bella from 600,000.00 to 400,000.00 on the first day of the term → new premium 1,360.00, difference −884.00 for the whole year → **−884.00**.

**Increases that need a review are refused.** If the new value would need an underwriting review under the rule in force, the endorsement is rejected with *"This increase requires an underwriting review, which endorsements cannot get. Cancel the policy and create a new quote."* The new quote then goes through review as usual.

## 9. Cancel a policy

Only an **Active** policy can be cancelled. **This cannot be undone.**

1. Open the policy and select **Cancel policy**.
2. Enter the **effective date** (same limits as an endorsement) and the **reason**.
3. Select **Cancel policy**. A yellow confirmation appears: *"Cancel policy … from … ? This cannot be undone."*
4. Check the date and select **Yes, cancel the policy**. To go back, select **Close**.

The refund is the annual premium in force, prorated for the days left from the effective date. The policy becomes **Cancelled** at once and shows *Cancelled from* with the effective date. It can no longer be endorsed or cancelled.

## 10. View or change the review rule

**Review rule** shows the version in force, in plain words, and its full history (who changed it, when and why).

To change it:

1. Select **Change rule**. The form starts with the values in force.
2. Set:
   - **Any business above (EUR)**: above this value every quote needs a review.
   - **High-risk types above (EUR)**: a lower limit for the types you check below.
   - **High-risk business types**: the types that use the lower limit.
   - **Reason for the change**: required.
3. Select **Create new version**.

The new version applies to **new quotes only**. Each quote keeps the version it was evaluated with, and shows it (*"Required under review rule version 2"*).

## 11. What the statuses mean

**Quotes**

| Status | Meaning | What you can do |
|---|---|---|
| Pending review | Needs an underwriting review. | Another agent approves or rejects it. |
| Ready to issue | No review needed, or approved. | Issue it while it is valid and its start date has not passed. |
| Issued | A policy was issued from it. | Open the policy. |
| Rejected | Rejected in review. | Nothing; create a new quote if needed. |
| Expired | Its 30 days of validity have ended. | Create a new quote. |

**Policies**

| Status | Meaning | What you can do |
|---|---|---|
| Active | In force, or will be in force from its start date. | Endorse or cancel it. |
| Cancelled | Cancelled; cover ends on the cancellation effective date. | Nothing; the history stays. |
| Expired | The term has ended. | Nothing; the history stays. |

## 12. Dates and jurisdictions

- **"Today" is the date in the policy's jurisdiction**, not on your computer. Late in the evening in Bogotá, it may already be tomorrow in Madrid. The forms show *"Today is … in …"* and only offer valid dates.
- **Business dates** (start, end, effective, valid until) are whole days.
- **Recording times** ("when" in the history) are shown in **your** local time. That is why a quote can say *"On 2026-12-06 in the jurisdiction, at 2026-12-05 21:27 your time"*: both are right.
- A policy's **term** is one year: it ends the day before the same date one year later (start 2026-12-06 → end 2027-12-05).
- Available jurisdictions: Spain, Portugal, Colombia, Mexico (Central), and in the United States New York, Illinois and California, and in Canada Ontario and British Columbia. Each one has a single time zone. The currency is always EUR.

## 13. Messages and what to do

Messages about a single field appear **under that field** in red. Other messages appear in a box at the top of the form or the page.

| Message | What to do |
|---|---|
| Enter your agent name (top right) before making changes. | Select **Change** in the top bar and enter your name. |
| Some fields are not valid. Check the messages under each field. | Correct the fields marked in red. |
| You created this quote. A different agent must review it. | Ask another agent to review it. |
| The quote has expired. Create a new quote. | Create a new quote. |
| The start date of this quote has passed. Create a new quote with a current start date. | Create a new quote. |
| This quote must be approved by another agent before it can be issued. | Wait for the review. |
| The effective date cannot be in the past. / … must be within the policy term. / … cannot be earlier than the latest change to the policy. | Choose a date in the range shown under the field. |
| The new insured value is the same as the current one. | Enter a different value. |
| This increase requires an underwriting review… | Cancel the policy and create a new quote. |
| The policy is no longer active, so it cannot be changed. | Reload the page: someone may have cancelled it, or it has expired. |
| Someone else changed this record at the same time. Reload the page and try again. | Reload and repeat your change if it still applies. |
| The server cannot be reached. | Check your connection or ask support whether the service is running. |
| Unexpected error. Reference: … | Report the reference to support. Nothing was saved. |

## 14. Questions agents ask

**Why can't I approve a quote?** You created it. A different agent must review it.

**Why is Issue policy disabled?** The quote is not *Ready to issue*. Hover over its status to see why.

**Why can't I choose yesterday as the effective date?** Changes cannot be backdated. The earliest date is today in the jurisdiction, or the date of the latest change if it is later.

**Can I undo a cancellation or correct an endorsement?** No. The history cannot be changed. To correct a value, record a new endorsement with the right value and a reason. A cancelled policy cannot be reactivated: create a new quote.

**Why is a premium movement 0.00?** For example, when both the old and the new value are priced at the 150.00 minimum. The change is still recorded so the history is complete.

**Why are quote or policy numbers sometimes skipped?** A number is reserved when the record is being saved. If saving fails (for example, two agents issued the same quote at the same moment), that number is not reused. Numbers are always unique.
