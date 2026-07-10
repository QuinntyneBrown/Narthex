(function () {
  "use strict";

  const ui = window.NarthexMocks;
  const icon = ui.icon;

  function modalHead(title, iconName, tone, eyebrow) {
    return [
      '<div class="modal-head">',
      '<div>',
      '<div class="modal-icon' + (tone ? " " + tone : "") + '">' + icon(iconName || "info") + '</div>',
      eyebrow ? '<div class="eyebrow">' + eyebrow + '</div>' : '',
      '<h2 id="dialog-title">' + title + '</h2>',
      '</div>',
      '<button class="btn ghost icon-only" type="button" aria-label="Close dialog" data-toast="Dialog left open|This static mock keeps the state visible.">' + icon("x") + '</button>',
      '</div>'
    ].join("");
  }

  function modalActions(secondary, primary, primaryClass, toastTitle, toastCopy) {
    return [
      '<div class="modal-actions">',
      '<button class="btn ghost" type="button" data-toast="No changes made|The dialog was dismissed.">' + secondary + '</button>',
      '<button class="btn ' + (primaryClass || "primary") + '" type="button" data-toast="' + toastTitle + '|' + toastCopy + '">' + primary + '</button>',
      '</div>'
    ].join("");
  }

  function registerDialog(key, title, config) {
    ui.register(key, {
      mode: "dialog",
      title: title,
      documentTitle: title + " — Narthex mock",
      wide: Boolean(config.wide),
      content: [
        modalHead(title, config.icon, config.tone, config.eyebrow),
        '<div class="modal-body">' + config.body + '</div>',
        config.actions
      ].join("")
    });
  }

  function banner(kind, iconName, title, copy, action) {
    return [
      '<div class="banner ' + kind + '">',
      icon(iconName, "icon-sm"),
      '<div class="banner-copy"><strong>' + title + '</strong><p>' + copy + '</p></div>',
      action ? '<div class="banner-action">' + action + '</div>' : '',
      '</div>'
    ].join("");
  }

  function card(title, label, labelClass, body) {
    return [
      '<section class="card">',
      '<div class="card-header"><h2>' + title + '</h2>',
      label ? '<span class="badge ' + (labelClass || "") + '">' + label + '</span>' : '',
      '</div>',
      '<div class="card-body">' + body + '</div>',
      '</section>'
    ].join("");
  }

  function systemIntro(eyebrow, title, copy) {
    return [
      '<div class="eyebrow">' + eyebrow + '</div>',
      '<h1>' + title + '</h1>',
      '<p class="muted">' + copy + '</p>'
    ].join("");
  }

  function errorText(message) {
    return '<span class="error-text">' + icon("warning", "icon-sm") + message + '</span>';
  }

  registerDialog("dialog-share-invite", "Share the invitation", {
    icon: "copy",
    eyebrow: "Unlisted group",
    body: [
      '<p class="muted">Send this link directly to colleagues you trust. The group does not appear in the Northwind Aerospace directory.</p>',
      '<div class="field" style="margin-top:20px">',
      '<span class="label">Invite link</span>',
      '<div class="copy-field"><div class="copy-value">https://narthex.app/i/7Qm4-Yp2a</div><button class="btn" type="button" data-copy="https://narthex.app/i/7Qm4-Yp2a">' + icon("copy", "icon-sm") + ' Copy</button></div>',
      '<span class="help">A recipient must sign in and verify an address for this workplace before joining.</span>',
      '</div>',
      '<div style="margin-top:18px">',
      banner("warning", "shield", "Share from a personal channel", "Do not post this link in an employer-wide channel or send it through a corporate mailing list."),
      '</div>'
    ].join(""),
    actions: '<div class="modal-actions"><button class="btn ghost" type="button" data-toast="No changes made|The dialog was dismissed.">Close</button><button class="btn primary" type="button" data-copy="https://narthex.app/i/7Qm4-Yp2a">' + icon("copy", "icon-sm") + ' Copy invitation</button></div>'
  });

  registerDialog("dialog-rotate-invite", "Replace the invite link?", {
    icon: "warning",
    tone: "warning",
    eyebrow: "Invitation security",
    body: [
      '<p>The current link will stop working immediately. Anyone who has not joined yet will need the new link.</p>',
      banner("warning", "info", "Current members keep access", "Replacing a link does not remove anyone who is already a member."),
      '<div class="field" style="margin-top:18px"><span class="label">Current link</span><div class="copy-value">https://narthex.app/i/7Qm4-Yp2a</div></div>',
      '<p class="tiny muted" style="margin-top:15px">Old links use the same generic “invitation unavailable” page as invalid links, so group existence is not disclosed.</p>'
    ].join(""),
    actions: modalActions("Keep current link", "Replace link", "danger", "Invite link replaced", "The old link can no longer be used.")
  });

  registerDialog("dialog-promote-member", "Make Daniel a steward?", {
    icon: "users",
    eyebrow: "Change role",
    body: [
      '<div class="cluster" style="margin-bottom:18px"><span class="avatar avatar-lg sage">DW</span><div><strong>Daniel Wong</strong><div class="small muted">Member since March 2026</div></div></div>',
      '<p>Daniel will be able to schedule and cancel gatherings, manage members, create invite links, and promote other stewards.</p>',
      banner("info", "info", "Shared stewardship", "A group may have more than one steward. This authority change is recorded in the audit log; content reading is not."),
      '<label class="checkbox" style="margin-top:18px"><input type="checkbox"> <span>I have spoken with Daniel and he has agreed to steward this group.</span></label>'
    ].join(""),
    actions: modalActions("Not now", "Make steward", "primary", "Daniel is now a steward", "The group now has two stewards.")
  });

  registerDialog("dialog-remove-member", "Remove Daniel from this group?", {
    icon: "logout",
    tone: "danger",
    eyebrow: "Remove member",
    body: [
      '<div class="cluster" style="margin-bottom:18px"><span class="avatar avatar-lg sage">DW</span><div><strong>Daniel Wong</strong><div class="small muted">Member · joined March 14, 2026</div></div></div>',
      '<p>Daniel will immediately lose access to this group’s gatherings, schedule, and member list.</p>',
      banner("warning", "lock", "Workspace verification is unchanged", "This removes group membership only. It does not create an employer-facing record or notify an employer."),
      '<p class="tiny muted" style="margin-top:15px">If Daniel has this group open, his next request will be denied.</p>'
    ].join(""),
    actions: modalActions("Keep member", "Remove member", "danger", "Daniel was removed", "He no longer has access to this group.")
  });

  registerDialog("dialog-leave-group", "Leave Morning Prayer?", {
    icon: "logout",
    tone: "warning",
    eyebrow: "Group membership",
    body: [
      '<p>You will lose access to this group’s private gatherings, schedule, and member list.</p>',
      banner("sage", "shield", "The group keeps a steward", "Marcus Hill remains an active steward, so the group can continue after you leave."),
      '<div style="margin-top:10px">' + banner("info", "info", "This group is unlisted", "To rejoin later, you will need a current invitation from a steward.") + '</div>',
      '<p class="tiny muted" style="margin-top:15px">Leaving this group does not delete your Narthex account or your verified workplace membership.</p>'
    ].join(""),
    actions: modalActions("Stay in group", "Leave group", "danger", "You left Morning Prayer", "The group is no longer available from your account.")
  });

  registerDialog("dialog-last-steward", "Choose a successor before leaving", {
    icon: "shield",
    tone: "warning",
    eyebrow: "Stewardship required",
    body: [
      banner("error", "warning", "You are the only steward", "A group must always have at least one active steward, so you cannot leave, remove your account, or change your role yet."),
      '<p style="margin-top:18px">Promote an active member to steward, then return here. This protects the group from disappearing when its founder leaves.</p>',
      '<div class="card card-pad" style="margin-top:18px"><div class="cluster"><span class="avatar sage">DW</span><div class="grow"><strong>Daniel Wong</strong><div class="tiny muted">Active member · joined March 2026</div></div><span class="badge">Member</span></div></div>'
    ].join(""),
    actions: '<div class="modal-actions"><button class="btn ghost" type="button" data-toast="You are still a steward|No membership changes were made.">Stay in group</button><a class="btn primary" href="members.html">Choose a successor</a></div>'
  });

  registerDialog("dialog-cancel-occurrence", "Cancel Friday’s gathering?", {
    icon: "calendar",
    tone: "danger",
    eyebrow: "One occurrence only",
    wide: true,
    body: [
      '<div class="card card-pad" style="margin-bottom:18px"><div class="cluster between"><div><strong>Morning Prayer</strong><div class="small muted">Friday, July 10 · 7:40–8:10 AM EDT</div></div><span class="badge clay">Hybrid</span></div></div>',
      banner("info", "calendar", "The recurring schedule continues", "Monday’s 7:40 AM gathering and all later occurrences are unchanged."),
      '<div class="field" style="margin-top:18px">',
      '<label class="label" for="cancellation-note">Note for members</label>',
      '<textarea class="textarea" id="cancellation-note" required>Marcus is travelling, so we will resume on Monday.</textarea>',
      '<span class="help">Required. This note appears on the cancelled occurrence and in its cancellation update.</span>',
      '</div>',
      '<p class="tiny muted" style="margin-top:14px">RSVPs close and scheduled reminders for this occurrence will not be sent.</p>'
    ].join(""),
    actions: modalActions("Keep gathering", "Cancel occurrence", "danger", "Friday’s gathering was cancelled", "Members will see the cancellation note; the recurring schedule continues.")
  });

  registerDialog("dialog-delete-account", "Permanently delete your account?", {
    icon: "warning",
    tone: "danger",
    eyebrow: "End-to-end erasure",
    wide: true,
    body: [
      '<p>This action cannot be undone. You will lose access to every workplace and group connected to this account.</p>',
      '<div class="stack">',
      banner("error", "warning", "Nothing is archived", "Your profile, workplace proof, memberships, and RSVPs are hard-deleted, not soft-deleted or retained in an archive."),
      banner("warning", "shield", "Transfer stewardship first", "If you are the only steward of any group, deletion is blocked until you promote a successor."),
      '</div>',
      '<div class="field" style="margin-top:19px"><label class="label" for="delete-confirmation">Type DELETE to confirm</label><input class="input" id="delete-confirmation" autocomplete="off" placeholder="DELETE"><span class="help">Erasure may take a short time to finish across active jobs and cached sessions.</span></div>',
      '<label class="checkbox" style="margin-top:17px"><input type="checkbox"> <span>I understand that this account and its private content cannot be restored.</span></label>'
    ].join(""),
    actions: modalActions("Keep account", "Delete account", "danger", "Erasure requested", "You will be signed out while account deletion completes.")
  });

  ui.register("state-auth-errors", {
    mode: "system",
    title: "Authentication errors",
    documentTitle: "Authentication errors — Narthex mock",
    content: [
      systemIntro("Identity · Error catalog", "We couldn’t verify that code", "Use specific, recoverable copy without confirming whether another person has an account."),
      '<div class="stack" style="margin-top:25px">',
      banner("error", "mail", "Enter a complete workplace address", "Use the address your workplace assigned to you, for example name@company.com."),
      banner("error", "warning", "Enter all six digits", "The code is incomplete. No verification attempt was made."),
      banner("error", "warning", "That code doesn’t match", "Check the six digits and try again. You have not been signed in."),
      banner("warning", "clock", "That code has expired", "Request a new code. Only the newest code will work.", '<button class="btn small-btn" type="button" data-toast="New code sent|Check your personal inbox.">Send new code</button>'),
      banner("error", "lock", "That code has already been used", "Request a new code to continue. A one-time code cannot be replayed."),
      banner("warning", "clock", "Wait before requesting another code", "You can request a new code in 42 seconds.", '<button class="btn small-btn" type="button" disabled>Send in 0:42</button>'),
      banner("error", "clock", "Too many attempts", "Try again in 15 minutes. Requesting more codes will not shorten the wait."),
      banner("info", "wifi", "You appear to be offline", "Reconnect, then try the same code again before requesting another one."),
      banner("error", "shield", "Workplace verification didn’t finish", "No workplace access was added. Try the same verification again; do not expose provisioning or tenant details."),
      banner("warning", "mail", "Choose a personal notification channel", "Gathering reminders cannot be delivered through the workplace address used for verification."),
      '</div>',
      '<section class="card card-pad" style="margin-top:20px">',
      '<h2>Address-safe conflict copy</h2>',
      '<p class="small muted">“We couldn’t use this address. Sign in with the account you used before or contact support.”</p>',
      '<p class="tiny muted">Do not expose the full work address, its stored hash, another identity-provider subject, or whether an unrelated account exists.</p>',
      '</section>',
      '<div style="margin-top:17px">' + banner("sage", "mail", "Keep the two codes distinct", "Account codes go to the personal sign-in address. Workplace-verification codes go to the work address only for verification—never for reminders.") + '</div>',
      '<div class="cluster" style="margin-top:21px"><button class="btn primary" type="button" data-toast="Verification retried|This static mock keeps the error states visible.">Try again</button><a class="btn ghost" href="index.html">Back to catalog</a></div>'
    ].join("")
  });

  ui.register("state-invite-errors", {
    mode: "system",
    title: "Invitation errors",
    documentTitle: "Invitation errors — Narthex mock",
    content: [
      systemIntro("Invitations · Safe failure states", "This invitation isn’t available", "Invalid, replaced, expired, and undiscoverable invitations share a neutral public response."),
      '<div class="stack" style="margin-top:25px">',
      banner("error", "lock", "Ask a steward for a current link", "The link may be incomplete or no longer current. We can’t provide details about a group from this link."),
      banner("warning", "shield", "Verify your workplace to continue", "Sign in first. Group details remain hidden until workplace verification succeeds."),
      banner("error", "warning", "This link can’t be used with your verified workplace", "Ask the person who invited you to check the link. No other workplace or group details are shown."),
      banner("sage", "check", "You already joined this group", "There is nothing else to accept.", '<button class="btn small-btn" type="button" data-toast="Opening group|Already-joined members go directly to the group.">Open group</button>'),
      banner("warning", "users", "Your membership changed while joining", "Refresh your groups before trying again. We did not add a second membership."),
      '</div>',
      '<section class="card card-pad" style="margin-top:20px"><h2>One non-leaking public message</h2><p class="small">Use “This invitation isn’t available” for a malformed token, a rotated token, an expired token, an unlisted group the viewer cannot access, or a group in another tenant.</p><p class="tiny muted">Do not say that the group was deleted, is Christian, belongs to a named employer, or has specific members.</p></section>',
      '<div class="cluster" style="margin-top:21px"><button class="btn primary" type="button" data-toast="Invitation checked|No additional group details are available.">Try another link</button><a class="btn ghost" href="index.html">Back to catalog</a></div>'
    ].join("")
  });

  ui.register("state-form-errors", {
    mode: "app",
    title: "Form errors and safeguards",
    documentTitle: "Form errors and safeguards — Narthex mock",
    eyebrow: "Validation catalog",
    description: "Representative accessible validation for group, gathering, and cancellation forms.",
    active: "group-settings",
    role: "Steward",
    narrow: true,
    content: [
      banner("error", "warning", "Review 6 fields", "Nothing has been saved. Move focus to this summary after submission, then link each item to its field."),
      '<div class="stack-lg" style="margin-top:20px">',
      card("Group and gathering", "5 errors", "red", [
        '<div class="field"><label class="label" for="error-group-name">Group name</label><input class="input invalid" id="error-group-name" aria-invalid="true" aria-describedby="error-group-name-message" value=""><span id="error-group-name-message">' + errorText("Enter a group name.") + '</span></div>',
        '<div class="field-row" style="margin-top:17px">',
        '<div class="field"><label class="label" for="error-zone">Timezone</label><input class="input invalid" id="error-zone" aria-invalid="true" aria-describedby="error-zone-message" value="EST"><span id="error-zone-message">' + errorText("Choose an IANA timezone, such as America/Toronto.") + '</span></div>',
        '<div class="field"><label class="label" for="error-duration">Duration</label><input class="input invalid" id="error-duration" aria-invalid="true" aria-describedby="error-duration-message" value="0"><span id="error-duration-message">' + errorText("Enter a duration greater than 0 minutes.") + '</span></div>',
        '</div>',
        '<div class="field"><label class="label" for="error-url">Meeting URL · required for Virtual or Hybrid</label><input class="input invalid" id="error-url" aria-invalid="true" aria-describedby="error-url-message" value="meet us online"><span id="error-url-message">' + errorText("Enter a complete meeting URL beginning with https://.") + '</span></div>',
        '<div class="field"><label class="label" for="error-recurrence">Custom recurrence</label><input class="input invalid" id="error-recurrence" aria-invalid="true" aria-describedby="error-recurrence-message" value="FREQ=WEEKLY;BYDAY="><span id="error-recurrence-message">' + errorText("Choose at least one weekday or enter a valid RFC 5545 recurrence rule.") + '</span></div>',
        '<div style="margin-top:17px">' + banner("info", "clock", "This local time is skipped on one date", "02:30 does not exist on the spring-forward date in America/Toronto. That occurrence shifts forward by the gap and materializes at 03:30 local (decision D1).") + '</div>',
        '<div style="margin-top:10px">' + banner("info", "clock", "This local time occurs twice on one date", "01:30 is ambiguous on the fall-back date. That occurrence resolves to the earlier instant (decision D2).") + '</div>'
      ].join("")),
      card("Occurrence cancellation", "1 error", "red",'<div class="field"><label class="label" for="error-cancel-note">Note for members</label><textarea class="textarea invalid" id="error-cancel-note" aria-invalid="true" aria-describedby="error-cancel-message"></textarea><span id="error-cancel-message">' + errorText("Explain why this occurrence is cancelled.") + '</span><span class="help">Only this occurrence will be cancelled; the recurring schedule continues.</span></div>'),
      '</div>'
    ].join("")
  });

  ui.register("state-access-errors", {
    mode: "system",
    title: "Access errors",
    documentTitle: "Access errors — Narthex mock",
    content: [
      systemIntro("Permissions · Non-disclosure", "This page isn’t available", "The default response must not confirm another workplace, unlisted group, member, or sensitive request exists."),
      '<div class="stack" style="margin-top:25px">',
      banner("error", "lock", "Check your link or return to your groups", "You may not have access, or the content may no longer be available."),
      banner("warning", "shield", "A steward needs to do that", "You can view this group, but only a steward can manage members, cancel occurrences, or rotate the invite link."),
      banner("warning", "mail", "Verify your workplace", "Complete workplace verification before accepting an invitation."),
      banner("error", "logout", "Your group access changed", "Return to your groups. Private content from this group is no longer available."),
      '</div>',
      '<section class="card card-pad" style="margin-top:20px"><h2>Sensitive deep links</h2><p class="small">A nonmember opening a group or occurrence URL receives the same “This page isn’t available” state as a nonexistent id. Never confirm that a restricted resource exists.</p><p class="tiny muted">Cross-workspace authorization failures follow the same rule and expose no tenant identifiers.</p></section>',
      '<section class="card card-pad" style="margin-top:20px"><h2>Role-aware rendering</h2><p class="small muted">Steward-only controls are absent—not merely disabled—when a Member opens the same surface.</p><div class="table-wrap"><table class="table"><thead><tr><th>Surface</th><th>Member</th><th>Steward</th></tr></thead><tbody><tr><td>Overview</td><td>RSVP and schedule</td><td>Invite and scheduling actions</td></tr><tr><td>Gathering</td><td>Respond and join</td><td>Create or cancel an occurrence</td></tr><tr><td>Membership</td><td>No management roster</td><td>Promote and remove</td></tr></tbody></table></div></section>',
      '<div style="margin-top:17px">' + banner("sage", "shield", "No employer access path", "There is no employer administrator role, workplace roster export, corporate SSO override, or participation report.") + '</div>',
      '<div class="cluster" style="margin-top:21px"><a class="btn primary" href="workspace-groups.html">Return to my groups</a><a class="btn ghost" href="index.html">Mock catalog</a></div>'
    ].join("")
  });

  ui.register("state-system-errors", {
    mode: "system",
    title: "System errors",
    documentTitle: "System errors — Narthex mock",
    content: [
      systemIntro("Reliability · Error catalog", "Something interrupted Narthex", "Keep the user’s next step clear and keep prayer text, tenant identifiers, and internal service details out of error copy."),
      '<div class="stack" style="margin-top:25px">',
      banner("info", "clock", "Loading your groups…", "Keep the existing page structure in place and announce loading without exposing cached content from another workspace."),
      banner("error", "wifi", "You’re offline", "Reconnect and try again. Nothing new was sent."),
      banner("error", "warning", "We couldn’t load this page", "Try again. If the problem continues, return to your groups."),
      banner("warning", "logout", "Your session expired", "Sign in again with your personal account. Workplace access will be rechecked after sign-in.", '<button class="btn small-btn" type="button" data-toast="Sign-in required|No corporate SSO handoff is used.">Sign in</button>'),
      banner("warning", "users", "This changed while you were editing", "Refresh to see the latest version before applying your change again."),
      banner("warning", "clock", "This is taking longer than expected", "Your change may still be processing. Refresh before submitting it again."),
      banner("error", "warning", "We couldn’t save your RSVP", "Your previous response is still in effect. Try again before leaving this page."),
      banner("warning", "copy", "Clipboard access was blocked", "Select and copy the invitation link manually. Do not move it into a corporate channel."),
      '</div>',
      '<section class="card card-pad" style="margin-top:20px"><h2>Safe diagnostic copy</h2><p class="small">“Reference: NX-7F24” is enough for support. Do not render database errors, email addresses, work-address hashes, workspace IDs, meeting URLs, encryption details, or identity-provider subjects.</p></section>',
      '<section class="card card-pad" style="margin-top:20px"><h2>Notification fallback states</h2><div class="stack"><div>' + banner("error", "mail", "No personal channel is available", "Add a personal notification email. Never fall back to the verified work address.") + '</div><div>' + banner("error", "warning", "Preferences weren’t saved", "The previous reminder settings are still active. Try again before leaving this page.") + '</div></div></section>',
      '<div class="cluster" style="margin-top:21px"><button class="btn primary" type="button" data-toast="Trying again|This static mock keeps the error visible.">Try again</button><a class="btn ghost" href="index.html">Back to catalog</a></div>'
    ].join("")
  });

  ui.register("state-content-lifecycle", {
    mode: "app",
    title: "Content lifecycle states",
    documentTitle: "Content lifecycle states — Narthex mock",
    eyebrow: "Cancellation · Erasure",
    description: "Terminal and transitional states must remove sensitive content rather than leaving a recoverable-looking archive.",
    active: "gatherings",
    role: "Steward",
    content: [
      '<div class="grid two">',
      card("No groups yet", "Empty", "plum", '<div class="empty-state" style="min-height:220px;padding:20px"><div class="empty-content"><div class="empty-icon">' + icon("users", "icon-lg") + '</div><h2>Your workplace list is quiet</h2><p>Create a group or open a current invitation. Unlisted groups never appear here automatically.</p><a class="btn primary" href="create-group.html">Create a group</a></div></div>'),
      card("No gatherings yet", "Empty", "plum", '<div class="empty-state" style="min-height:220px;padding:20px"><div class="empty-content"><div class="empty-icon">' + icon("calendar", "icon-lg") + '</div><h2>Nothing scheduled</h2><p>When a steward schedules a recurring gathering, its occurrences appear here in local time.</p><a class="btn" href="create-gathering.html">Schedule a gathering</a></div></div>'),
      card("Friday’s occurrence", "Cancelled", "red", [
        '<div class="event-card" style="padding:0"><div class="date-tile"><span class="month">Jul</span><span class="day">10</span></div><div class="event-main"><h3>Morning Prayer</h3><div class="event-meta"><span>' + icon("clock", "icon-sm") + ' 7:40–8:10 AM EDT</span><span>' + icon("x", "icon-sm") + ' Cancelled</span></div></div><button class="btn small-btn" type="button" disabled>RSVP closed</button></div>',
        '<div style="margin-top:17px">' + banner("warning", "info", "Marcus is travelling", "We will resume on Monday. The recurring schedule and later occurrences are unchanged.") + '</div>',
        '<p class="tiny muted" style="margin-top:13px">T-12h and T-15m reminders for this occurrence are suppressed.</p>'
      ].join("")),
      card("Wednesday’s occurrence", "Ended", "plum", [
        '<div class="event-card" style="padding:0"><div class="date-tile"><span class="month">Jul</span><span class="day">8</span></div><div class="event-main"><h3>Morning Prayer</h3><div class="event-meta"><span>' + icon("clock", "icon-sm") + ' 7:40–8:10 AM EDT</span><span>' + icon("check", "icon-sm") + ' Ended</span></div></div><button class="btn small-btn" type="button" disabled>RSVP closed</button></div>',
        '<p class="tiny muted" style="margin-top:15px">RSVPs are closed. The stable occurrence remains available for its non-sensitive schedule history.</p>'
      ].join("")),
      card("Account erasure", "Processing", "amber", [
        '<div class="cluster between"><div><strong>Removing account data</strong><div class="small muted">Signed out on all active sessions</div></div><span class="status warning">In progress</span></div>',
        '<div style="margin-top:17px">' + banner("warning", "clock", "Erasure is still running", "Personal-data removal and active-session revocation must finish before completion is reported.") + '</div>',
        '<p class="tiny muted" style="margin-top:13px">If the account is a group’s only steward, this state cannot begin until a successor is promoted.</p>'
      ].join("")),
      card("Invite link replaced", "Terminal", "plum", [
        '<div class="copy-value">https://narthex.app/i/7Qm4-Yp2a</div>',
        '<div style="margin-top:14px">' + banner("error", "lock", "This invitation isn’t available", "The old token reveals no group name, workplace, visibility, membership, or reason it stopped working.") + '</div>',
        '<p class="tiny muted" style="margin-top:13px">Current members keep access; only the invitation token changes.</p>'
      ].join("")),
      '</div>'
    ].join("")
  });
}());
