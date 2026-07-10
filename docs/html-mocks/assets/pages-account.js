(function () {
  "use strict";

  const N = window.NarthexMocks;
  const I = N.icon;

  function accountTabs(active) {
    const tabs = [
      ["profile", "profile-settings.html", "Profile"],
      ["notifications", "notification-settings.html", "Notifications"],
      ["privacy", "privacy-settings.html", "Privacy & data"]
    ];
    return '<nav class="tabs" aria-label="Account settings">' + tabs.map(function (tab) {
      return '<a class="tab' + (active === tab[0] ? " is-active" : "") + '" href="' + tab[1] + '"' + (active === tab[0] ? ' aria-current="page"' : "") + ">" + tab[2] + "</a>";
    }).join("") + "</nav>";
  }

  N.register("profile-settings", {
    title: "Your profile",
    eyebrow: "Personal account",
    description: "The small amount of information Narthex needs to address you and show local gathering times.",
    active: "profile",
    role: "Member",
    narrow: true,
    content: function () {
      return [
        accountTabs("profile"),
        '<form class="stack-lg" data-mock-form data-success="Profile saved" data-success-detail="Your display name and timezone are up to date.">',
        '<section class="card card-pad-lg" aria-labelledby="profile-heading">',
        '<div class="cluster between"><div><h2 id="profile-heading">About you</h2><p class="muted small">Visible only inside groups you join.</p></div><span class="avatar avatar-xl clay">PB</span></div>',
        '<div class="field"><label class="label" for="display-name">Display name</label><input class="input" id="display-name" value="Priya B." autocomplete="name"><span class="help">Use a name your group will recognize. A full legal name is not required.</span></div>',
        '<div class="field"><label class="label" for="personal-zone">Your timezone</label><select class="select" id="personal-zone"><option selected>America/Toronto — Eastern Time</option><option>America/Vancouver — Pacific Time</option><option>Europe/London — United Kingdom</option></select><span class="help">Gatherings remain anchored to the group’s timezone; we’ll label any difference clearly.</span></div>',
        '<div class="cluster" style="justify-content:flex-end;margin-top:22px"><button class="btn primary" type="submit">Save profile</button></div>',
        "</section>",
        '<section class="card card-pad-lg" aria-labelledby="identity-heading"><h2 id="identity-heading">Account & workplace</h2>',
        '<div class="list">',
        '<div class="list-row">' + I("mail") + '<div class="list-main"><strong>Personal sign-in</strong><span>p•••••@proton.me · verified</span></div><span class="badge sage">Private channel</span></div>',
        '<div class="list-row">' + I("shield") + '<div class="list-main"><strong>Workplace membership</strong><span>Verified for northwind.example on July 9, 2026</span></div><span class="badge plum">Domain only</span></div>',
        '<div class="list-row">' + I("users") + '<div class="list-main"><strong>Group roles</strong><span>Member in Morning Prayer · Steward in Faith at Flight Systems</span></div><a class="btn small-btn" href="workspace-groups.html">View groups</a></div>',
        "</div>",
        '<div class="banner sage" style="margin-top:20px">' + I("lock") + '<div class="banner-copy"><strong>Your work address is not profile data</strong><p>After verification, Narthex retains a salted hash to prevent duplicate accounts. The plaintext address is not stored or shown here.</p></div></div>',
        "</section></form>"
      ].join("");
    }
  });

  N.register("notification-settings", {
    title: "Notification preferences",
    eyebrow: "Personal account",
    description: "Choose how Narthex reaches you before a gathering. Defaults are intentionally quiet.",
    active: "notifications",
    role: "Member",
    narrow: true,
    actions: '<a class="btn" href="notification-previews.html">Preview messages</a>',
    content: function () {
      return [
        accountTabs("notifications"),
        '<div class="banner sage" style="margin-bottom:20px">' + I("shield") + '<div class="banner-copy"><strong>Never sent through work email</strong><p>Gathering reminders and group content use only the personal channels below. Your verified work address is only a workplace key.</p></div></div>',
        '<form class="stack-lg" data-mock-form data-success="Preferences saved" data-success-detail="Your next reminder will arrive 15 minutes before Morning Prayer.">',
        '<section class="card card-pad-lg" aria-labelledby="channel-heading"><div class="cluster between"><div><h2 id="channel-heading">Personal channel</h2><p class="muted small">Reminders are delivered by email to your personal address.</p></div><span class="badge sage">1 active</span></div>',
        '<div class="setting-row"><div class="cluster grow">' + I("mail") + '<div class="setting-copy"><strong>Personal email</strong><span>p•••••@proton.me · verified</span></div></div><button class="switch is-on" type="button" role="switch" aria-checked="true" aria-label="Personal email reminders"></button></div>',
        "</section>",
        '<section class="card card-pad-lg" aria-labelledby="timing-heading"><h2 id="timing-heading">Reminder timing</h2><p class="muted small">Shown for all your gatherings in this v1 mock; per-group scope is still a product decision.</p>',
        '<div class="setting-row"><div class="setting-copy"><strong>15 minutes before</strong><span>On by default — useful as you arrive or open a meeting link.</span></div><button class="switch is-on" type="button" role="switch" aria-checked="true" aria-label="15 minute reminder"></button></div>',
        '<div class="setting-row"><div class="setting-copy"><strong>12 hours before</strong><span>Off by default — an evening reminder for morning gatherings.</span></div><button class="switch" type="button" role="switch" aria-checked="false" aria-label="12 hour reminder"></button></div>',
        "</section>",
        '<div class="cluster" style="justify-content:flex-end"><button class="btn primary" type="submit">Save preferences</button></div>',
        "</form>"
      ].join("");
    }
  });

  N.register("privacy-settings", {
    title: "Privacy & your data",
    eyebrow: "Member-owned by design",
    description: "A plain-language view of what Narthex keeps, what it deletes, and what your employer can never access.",
    active: "privacy",
    role: "Member",
    narrow: true,
    content: function () {
      return [
        accountTabs("privacy"),
        '<section class="card dark card-pad-lg" aria-labelledby="privacy-promise"><span class="badge clay">The central promise</span><h2 id="privacy-promise" style="font-size:1.9rem;margin-top:15px">Your workplace defines who you can discover. It does not administer you.</h2><p class="muted">Northwind Aerospace has no Narthex account, console, roster, report, or export. Signing in never federates to its corporate identity system.</p></section>',
        '<section class="card card-pad-lg" style="margin-top:20px" aria-labelledby="data-heading"><h2 id="data-heading">What is kept</h2>',
        '<div class="list">',
        '<div class="list-row">' + I("check") + '<div class="list-main"><strong>Your personal account</strong><span>Display name, personal sign-in identity, personal notification channel, and timezone.</span></div></div>',
        '<div class="list-row">' + I("check") + '<div class="list-main"><strong>Workplace proof</strong><span>The northwind.example domain, verification date, and a salted hash — not the plaintext work address.</span></div></div>',
        '<div class="list-row">' + I("check") + '<div class="list-main"><strong>Group participation</strong><span>Your memberships, roles, and RSVPs.</span></div></div>',
        '<div class="list-row">' + I("x") + '<div class="list-main"><strong>Reading activity</strong><span>Not collected. Narthex does not log who read group content.</span></div></div>',
        "</div></section>",
        '<section class="card card-pad-lg" style="margin-top:20px" aria-labelledby="residency-heading"><div class="cluster between"><h2 id="residency-heading">Where your data lives</h2><span class="badge plum">Canada Central</span></div><p class="muted">All data is stored in the Canada Central region and encrypted in transit. Authority changes (joins, removals, promotions) are audited; reading is never audited.</p></section>',
        '<section class="card card-pad-lg" style="margin-top:20px" aria-labelledby="consent-heading"><div class="cluster between"><div><h2 id="consent-heading">Your consent</h2><p class="muted small">Explicitly accepted July 9, 2026 · version 0.1</p></div><span class="status success">Active</span></div><p class="small">You consented to processing workplace verification and group participation for the purposes you chose. You can withdraw and request erasure.</p><button class="btn" type="button" data-toast="Consent record opened|The production product would show the exact text and version you accepted.">Review consent record</button></section>',
        '<section class="card card-pad-lg" style="margin-top:20px;border-color:#e1b8b5" aria-labelledby="erase-heading"><h2 id="erase-heading">Erase your account</h2><p class="muted">This removes your memberships and personal data and signs you out everywhere. If you are a group’s last steward, you must first promote a successor.</p><a class="btn danger" href="dialog-delete-account.html">Start account erasure</a></section>'
      ].join("");
    }
  });

  N.register("notification-previews", {
    title: "Reminder previews",
    eyebrow: "Delivery artifacts",
    description: "Examples for the T−15 minute and T−12 hour email reminders across in-person, virtual, and hybrid gatherings.",
    active: "notifications",
    role: "Member",
    actions: '<a class="btn" href="notification-settings.html">Back to preferences</a>',
    content: function () {
      return [
        '<div class="grid main-aside">',
        '<section class="stack-lg" aria-label="Email examples">',
        '<article class="card"><div class="card-header"><div><span class="badge clay">Personal email · T−15m</span><h2 style="margin-top:10px">Morning Prayer starts at 7:40</h2></div><span class="brand-mark" aria-hidden="true"></span></div><div class="card-body"><p>Good morning, Priya.</p><p><strong>Morning Prayer</strong> begins in 15 minutes.</p><div class="card accent card-pad"><div class="event-meta"><span>' + I("clock", "icon-sm") + '7:40–8:10 AM EDT</span><span>' + I("map", "icon-sm") + 'Boardroom 4C</span><span>' + I("video", "icon-sm") + 'Hybrid</span></div></div><div class="cluster" style="margin-top:18px"><button class="btn primary" type="button">Open gathering</button><span class="small muted">Sent to p•••••@proton.me</span></div></div><div class="card-footer small muted">You chose a reminder 15 minutes before. Narthex never sends group notifications through your work address.</div></article>',
        '<article class="card"><div class="card-header"><div><span class="badge plum">Personal email · T−12h</span><h2 style="margin-top:10px">Morning Prayer is tomorrow</h2></div></div><div class="card-body"><p>Your gathering is tomorrow, Friday, July 10 at <strong>7:40 AM EDT</strong>.</p><p class="muted small">This optional timing is off by default.</p></div></article>',
        "</section>",
        '<aside class="stack-lg">',
        '<section class="card card-pad"><h2>Cancellation update</h2><p class="small">“Friday’s gathering was cancelled. Open Narthex to read the steward’s note.” Sent to your personal email only.</p><span class="badge amber">Reminder suppressed</span></section>',
        '<section class="card card-pad"><h2>What is never sent</h2><p class="small muted">No reminder, cancellation, or group content ever goes to the verified work address. That address receives exactly one kind of message: its verification code.</p><span class="badge sage">Personal channel only</span></section>',
        "</aside></div>"
      ].join("");
    }
  });

  N.register("product-decisions", {
    title: "Product decisions",
    eyebrow: "MVP scope · docs/specs",
    description: "Decisions the MVP specs settled (see docs/specs/L2.md, D1–D6) and questions that remain open for post-MVP work.",
    active: "groups",
    role: "Steward",
    actions: '<a class="btn" href="index.html">Back to catalog</a>',
    content: function () {
      return [
        '<div class="banner sage" style="margin-bottom:22px">' + I("check") + '<div class="banner-copy"><strong>The MVP cut is documented</strong><p>Prayer requests, announcements, live presence, workplace discovery, push notifications, and social sign-in are deferred. Decided behavior below cites docs/specs/L2.md.</p></div></div>',
        '<div class="grid two">',
        '<article class="card card-pad"><div class="cluster between"><span class="badge sage">Decided · D1/D2</span><span class="tiny muted">DST resolution</span></div><h2 style="margin-top:14px">Nonexistent & ambiguous local times</h2><p class="small muted">A 2:30 AM slot skipped by spring-forward shifts forward by the gap (to 3:30). A repeated 1:30 AM on fall-back resolves to the earlier instant.</p><div class="banner info">' + I("clock") + '<div class="banner-copy"><strong>Resolved per occurrence at materialization</strong><p>7:40 AM stays 7:40 AM; edge times follow D1 and D2.</p></div></div></article>',
        '<article class="card card-pad"><div class="cluster between"><span class="badge sage">Decided · D5</span><span class="tiny muted">Naming</span></div><h2 style="margin-top:14px">“Morning Prayer,” not “Lauds”</h2><p class="small muted">The user-facing label is Morning Prayer. Lauds remains the internal archetype name only.</p><div class="choice-grid two" role="radiogroup" aria-label="Naming decision"><div class="choice-card is-selected" data-choice role="radio" aria-checked="true"><strong>Morning Prayer</strong><span>User-facing label</span>' + I("check", "choice-check") + '</div><div class="choice-card" data-choice role="radio" aria-checked="false"><strong>Lauds</strong><span>Internal only</span>' + I("check", "choice-check") + "</div></div></article>",
        '<article class="card card-pad"><div class="cluster between"><span class="badge sage">Decided · D4</span><span class="tiny muted">RSVP</span></div><h2 style="margin-top:14px">No clearing back to “No response”</h2><p class="small muted">A member may switch between Attending and Not attending until the occurrence starts. A saved response cannot be reset, and there is no Maybe.</p></article>',
        '<article class="card card-pad"><div class="cluster between"><span class="badge sage">Decided · D3/D6</span><span class="tiny muted">Audience & visibility</span></div><h2 style="margin-top:14px">Reminder audience; unlisted only</h2><p class="small muted">Reminders go to all active members except those who declined, per each member’s toggles. Every MVP group is unlisted; there is no Discoverable level anywhere.</p></article>',
        '<article class="card card-pad"><div class="cluster between"><span class="badge amber">Open · §11.1</span><span class="tiny muted">Post-MVP</span></div><h2 style="margin-top:14px">Annual re-verification</h2><p class="small muted">The MVP accepts workspace access until a steward removes it. Whether members must re-prove their workplace annually remains open.</p><div class="banner info">' + I("shield") + '<div class="banner-copy"><strong>Workplace check due in 14 days</strong><p>Would access pause if a former employee cannot receive the code?</p></div></div></article>',
        '<article class="card card-pad"><div class="cluster between"><span class="badge amber">Open · §11.2</span><span class="tiny muted">Post-MVP</span></div><h2 style="margin-top:14px">Inactive sole steward</h2><p class="small muted">The last-steward invariant blocks voluntary departure only. A proposal offers stewardship to the longest-tenured member after 60 days of steward inactivity.</p><div class="card accent card-pad"><span class="badge clay">Offer concept</span><h3 style="margin-top:10px">Help Morning Prayer continue</h3><p class="small muted">Marcus has been inactive for 60 days. Would you consider becoming a steward?</p></div></article>',
        "</div>"
      ].join("");
    }
  });
}());
