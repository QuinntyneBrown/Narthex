(function () {
  "use strict";

  const mocks = window.NarthexMocks;
  if (!mocks) return;

  const icon = mocks.icon;

  function rsvpControl(selected, label) {
    const states = [
      { key: "attending", text: "Attending" },
      { key: "not-attending", text: "Not attending" }
    ];
    return [
      '<div class="stack">',
      '<div class="cluster between"><span class="status warning">' + (selected === "none" ? "No response" : selected === "attending" ? "Attending" : "Not attending") + '</span>',
      '<div class="segmented" role="group" aria-label="' + (label || "RSVP response") + '">',
      states.map(function (state) {
        const active = selected === state.key;
        return '<button class="segment' + (active ? " is-active" : "") + '" type="button" aria-pressed="' + String(active) + '">' + state.text + "</button>";
      }).join(""),
      "</div></div>",
      '<span class="help">No response is the initial state. A saved response can be switched but not cleared; there is no “Maybe.”</span>',
      "</div>"
    ].join("");
  }

  function privacyBanner(title, copy) {
    return '<div class="banner">' + icon("lock") + '<div class="banner-copy"><strong>' + title + "</strong><p>" + copy + "</p></div></div>";
  }

  function formFooter(cancelHref, submitLabel) {
    return [
      '<div class="card-footer cluster between">',
      '<a class="btn ghost" href="' + cancelHref + '">Cancel</a>',
      '<button class="btn primary" type="submit">' + submitLabel + icon("arrow", "icon-sm") + "</button>",
      "</div>"
    ].join("");
  }

  mocks.register("create-group", {
    active: "groups",
    role: "Member",
    group: "New group",
    eyebrow: "Workspace · Northwind Aerospace",
    title: "Create a workplace prayer group",
    description: "Start a member-owned group for colleagues at your verified workplace. Northwind Aerospace is a discovery boundary, not an administrator.",
    narrow: true,
    content: function () {
      return `
        <div class="stack-lg">
          ${privacyBanner("Private from your employer", "Your employer is not notified, cannot administer this group, and cannot see its membership or content.")}
          <form class="card" data-navigate="group-created.html">
            <div class="card-header">
              <div><h2>Group details</h2><p class="muted small">You will become this group’s first Steward.</p></div>
              <span class="badge plum">Steward</span>
            </div>
            <div class="card-body stack-lg">
              <div class="field">
                <label class="label" for="group-name">Group name</label>
                <input class="input" id="group-name" name="groupName" value="Morning Prayer at Northwind" autocomplete="off" required>
                <span class="help">Visible only to members of this group.</span>
              </div>
              <div class="field">
                <label class="label" for="group-timezone">Group timezone</label>
                <select class="select" id="group-timezone" name="timezone" required>
                  <option selected>America/Toronto</option>
                  <option>America/Vancouver</option>
                  <option>America/Edmonton</option>
                  <option>America/Halifax</option>
                  <option>Europe/London</option>
                </select>
                <span class="help">Use an IANA timezone. Gathering times remain fixed to the local wall clock when daylight-saving time changes.</span>
              </div>
              <div class="banner">${icon("lock")}<div class="banner-copy"><strong>Unlisted, always</strong><p>Every group is reachable by its rotating invite link only. It is never listed, searchable, or enumerable inside the workplace.</p></div></div>
              <section class="card card-pad accent" aria-labelledby="first-gathering-heading">
                <div class="cluster between">
                  <div><h2 id="first-gathering-heading">First gathering <span class="optional">· optional</span></h2><p class="muted small">Include Morning Prayer now to finish setup in one short flow.</p></div>
                  <label class="checkbox"><input type="checkbox" name="includeFirstGathering" checked><span>Include</span></label>
                </div>
                <div class="divider" style="margin:16px 0"></div>
                <div class="field-row">
                  <div class="field"><label class="label" for="first-gathering-title">Title</label><input class="input" id="first-gathering-title" name="firstGatheringTitle" value="Morning Prayer"></div>
                  <div class="field"><label class="label" for="first-gathering-recurrence">Recurrence</label><select class="select" id="first-gathering-recurrence" name="firstGatheringRecurrence"><option>Every weekday</option><option selected>Mon/Wed/Fri</option><option>Weekly on…</option><option>Custom</option></select></div>
                </div>
                <div class="field-row">
                  <div class="field"><label class="label" for="first-gathering-date">First date</label><input class="input" id="first-gathering-date" name="firstGatheringDate" type="date" value="2026-07-10"></div>
                  <div class="field"><label class="label" for="first-gathering-time">Local start time</label><input class="input" id="first-gathering-time" name="firstGatheringTime" type="time" value="07:40"><span class="help">America/Toronto · local wall clock</span></div>
                </div>
                <div class="field-row">
                  <div class="field"><label class="label" for="first-gathering-duration">Duration</label><div class="cluster"><input class="input" id="first-gathering-duration" name="firstGatheringDuration" type="number" min="5" step="5" value="30" style="max-width:130px"><span class="small muted">minutes</span></div></div>
                  <div class="field"><label class="label" for="first-gathering-location">Location type</label><select class="select" id="first-gathering-location" name="firstGatheringLocation"><option>In person</option><option>Virtual</option><option selected>Hybrid</option></select></div>
                </div>
                <div class="field-row">
                  <div class="field"><label class="label" for="first-gathering-room">Room or place</label><input class="input" id="first-gathering-room" name="firstGatheringRoom" value="Boardroom 4C"></div>
                  <div class="field"><label class="label" for="first-gathering-url">Meeting URL</label><input class="input" id="first-gathering-url" name="firstGatheringUrl" type="url" value="https://meet.example.com/northwind-morning"></div>
                </div>
                <div class="banner info" style="margin-top:16px">${icon("clock")}<div class="banner-copy"><strong>Timezone inherited from the group</strong><p>Occurrences stay at 7:40 AM in America/Toronto across daylight-saving changes. The full recurrence editor remains available after creation.</p></div></div>
              </section>
            </div>
            ${formFooter("workspace-groups.html", "Create group")}
          </form>
          <div class="cluster center" style="justify-content:center">
            <span class="small muted">Next: copy a rotating invite link, then optionally schedule the first gathering.</span>
          </div>
        </div>`;
    }
  });

  mocks.register("group-created", {
    active: "home",
    role: "Steward",
    userName: "Priya B.",
    userInitials: "PB",
    eyebrow: "Group created",
    title: "Your threshold is ready.",
    description: "The group is unlisted and its first Morning Prayer gathering is scheduled.",
    narrow: true,
    content: function () {
      return `
        <div class="stack-lg">
          <div class="banner sage" role="status">${icon("check")}<div class="banner-copy"><strong>Group and first gathering created</strong><p>You are its first Steward. The group always needs at least one Steward.</p></div></div>
          <section class="card card-pad-lg accent" aria-labelledby="invite-title">
            <div class="cluster between">
              <div><span class="badge clay">Private invite</span><h2 id="invite-title" style="margin-top:12px">Bring the first people in</h2></div>
              ${icon("mail", "icon-lg")}
            </div>
            <p class="muted">Share this link through a personal channel. Do not send it from a corporate calendar or mailing list.</p>
            <div class="copy-field" style="margin:18px 0 12px">
              <span class="copy-value">https://narthex.app/i/7Qm4-Yp2a</span>
              <button class="btn" type="button" data-copy="https://narthex.app/i/7Qm4-Yp2a">${icon("copy", "icon-sm")} Copy link</button>
            </div>
            <p class="help">The link can be rotated by a Steward. Rotating it stops the previous link from working.</p>
          </section>
          <section class="card card-pad" aria-labelledby="created-summary">
            <h2 id="created-summary">Morning Prayer at Northwind</h2>
            <div class="list">
              <div class="list-row">${icon("clock")}<div class="list-main"><strong>America/Toronto</strong><span>Default local timezone</span></div></div>
              <div class="list-row">${icon("lock")}<div class="list-main"><strong>Unlisted</strong><span>Visible by invite link only</span></div></div>
              <div class="list-row">${icon("calendar")}<div class="list-main"><strong>Morning Prayer · Mon/Wed/Fri at 7:40 AM</strong><span>First occurrence Friday, July 10 · Boardroom 4C + virtual</span></div><span class="badge sage">Scheduled</span></div>
              <div class="list-row">${icon("users")}<div class="list-main"><strong>Priya B. · Steward</strong><span>One active member</span></div></div>
            </div>
          </section>
          <div class="cluster between">
            <div class="cluster"><a class="btn" href="group-overview.html">Go to group overview</a><a class="btn ghost" href="dialog-share-invite.html">Sharing options</a></div>
            <a class="btn primary" href="gatherings.html">View gathering schedule ${icon("arrow", "icon-sm")}</a>
          </div>
        </div>`;
    }
  });

  mocks.register("group-overview", {
    active: "home",
    role: "Member",
    eyebrow: "Thursday, July 9",
    title: "Good morning, Priya.",
    description: "Here is what is happening in Morning Prayer at Northwind.",
    actions: '<a class="btn primary" href="gatherings.html">' + icon("calendar", "icon-sm") + " View schedule</a>",
    content: function () {
      return `
        <div class="stack-lg">
          <div class="grid main-aside">
            <section class="card card-pad-lg accent" aria-labelledby="next-gathering-title">
              <div class="cluster between">
                <span class="badge clay">Next gathering</span>
                <a class="small" href="occurrence-detail.html">View occurrence ${icon("arrow", "icon-sm")}</a>
              </div>
              <h2 id="next-gathering-title" style="margin-top:14px">Morning Prayer</h2>
              <div class="event-meta" style="margin-bottom:18px">
                <span>${icon("calendar", "icon-sm")} <time datetime="2026-07-10">Friday, July 10</time></span>
                <span>${icon("clock", "icon-sm")} <time datetime="2026-07-10T07:40:00-04:00">7:40–8:10 AM EDT</time></span>
                <span>${icon("map", "icon-sm")} Boardroom 4C · Hybrid</span>
              </div>
              <div class="calendar-strip" aria-label="Week of July 8">
                <div class="calendar-day"><span>Wed</span><strong>8</strong></div>
                <div class="calendar-day"><span>Thu</span><strong>9</strong></div>
                <div class="calendar-day today"><span>Fri</span><strong>10</strong><i aria-hidden="true"></i></div>
                <div class="calendar-day"><span>Sat</span><strong>11</strong></div>
                <div class="calendar-day"><span>Sun</span><strong>12</strong></div>
                <div class="calendar-day has-event"><span>Mon</span><strong>13</strong><i aria-hidden="true"></i></div>
                <div class="calendar-day"><span>Tue</span><strong>14</strong></div>
              </div>
              <div class="divider" style="margin:21px 0"></div>
              <div class="cluster between">
                <div><strong class="small">Your RSVP</strong><p class="help">Response begins as No response.</p></div>
                ${rsvpControl("none", "RSVP for Friday, July 10")}
              </div>
            </section>
            <aside class="stack" aria-label="Group snapshot">
              <section class="card card-pad">
                <span class="badge sage">3 attending</span>
                <h2 style="margin-top:12px">You will not arrive alone.</h2>
                <p class="muted small">Three members have RSVP’d attending for Friday morning.</p>
                <div class="presence-stack" aria-label="Members attending">
                  <span class="avatar clay" title="Marcus">MK</span><span class="avatar sage" title="Daniel">DO</span><span class="avatar gold" title="Leah">LC</span>
                </div>
              </section>
              <section class="card card-pad">
                <div class="cluster between"><strong class="small">Series</strong><span class="badge plum">Active</span></div>
                <p class="small" style="margin:11px 0 2px">Mon/Wed/Fri · 7:40 AM</p>
                <p class="help">America/Toronto · local wall-clock time</p>
                <a class="small" href="gatherings.html">See the schedule</a>
              </section>
            </aside>
          </div>
          <div class="grid two">
            <section class="card card-pad" aria-labelledby="cancellation-note-title">
              <div class="cluster between"><h2 id="cancellation-note-title">Recent cancellation</h2><a class="small" href="gatherings.html">Full schedule</a></div>
              <div class="banner warning" style="margin-top:14px">${icon("info")}<div class="banner-copy"><strong>No prayer Monday, August 3</strong><p>Marcus is travelling. The recurring series continues Wednesday.</p></div></div>
            </section>
            <section class="card card-pad" aria-labelledby="reminder-summary-title">
              <div class="cluster between"><h2 id="reminder-summary-title">Your reminder</h2><a class="small" href="notification-settings.html">Settings</a></div>
              <p class="small" style="margin-top:14px">An email arrives at your personal address 15 minutes before each gathering you have not declined.</p>
              <span class="badge sage">T−15m · on</span>
            </section>
          </div>
        </div>`;
    }
  });

  mocks.register("gatherings", {
    active: "gatherings",
    role: "Steward",
    eyebrow: "Recurring gathering",
    title: "Gatherings",
    description: "Each morning has its own stable occurrence, RSVP state, and cancellation note.",
    actions: '<a class="btn primary" href="create-gathering.html">' + icon("plus", "icon-sm") + " New gathering</a>",
    content: function () {
      return `
        <div class="stack-lg">
          <div class="banner info">${icon("clock")}<div class="banner-copy"><strong>7:40 AM stays 7:40 AM</strong><p>This series uses local wall-clock time in the IANA zone America/Toronto. Each occurrence is resolved separately across daylight-saving changes.</p></div></div>
          <section class="card" aria-labelledby="series-title">
            <div class="card-header">
              <div><span class="badge plum">Active series</span><h2 id="series-title" style="margin-top:9px">Morning Prayer</h2><p class="muted small">Monday, Wednesday, and Friday · 7:40–8:10 AM · America/Toronto</p></div>
              <button class="btn ghost icon-only" type="button" aria-label="More series actions" data-toast="Series actions|Editing a recurrence requires choosing how future occurrences are affected.">${icon("more")}</button>
            </div>
            <div class="card-body">
              <div class="metric-row">
                <div class="metric"><span class="metric-value">3</span><span class="metric-label">weekly occurrences</span></div>
                <div class="metric"><span class="metric-value">30</span><span class="metric-label">minutes</span></div>
                <div class="metric"><span class="metric-value">90</span><span class="metric-label">days materialized ahead</span></div>
              </div>
            </div>
          </section>
          <section aria-labelledby="upcoming-title">
            <div class="cluster between" style="margin-bottom:12px"><h2 id="upcoming-title">Upcoming occurrences</h2><span class="small muted">All times shown in America/Toronto</span></div>
            <div class="stack">
              <article class="card event-card">
                <div class="date-tile"><span class="month">Jul</span><span class="day">10</span></div>
                <div class="event-main"><h3><a href="occurrence-detail.html">Friday Morning Prayer</a></h3><div class="event-meta"><span>${icon("clock", "icon-sm")} 7:40–8:10 AM EDT</span><span>${icon("map", "icon-sm")} Boardroom 4C · Hybrid</span><span>${icon("users", "icon-sm")} 3 attending</span></div></div>
                <div class="event-actions"><span class="status warning">No response</span><a class="btn small-btn" href="occurrence-detail.html">Respond</a></div>
              </article>
              <article class="card event-card">
                <div class="date-tile"><span class="month">Jul</span><span class="day">13</span></div>
                <div class="event-main"><h3>Monday Morning Prayer</h3><div class="event-meta"><span>${icon("clock", "icon-sm")} 7:40–8:10 AM EDT</span><span>${icon("map", "icon-sm")} Boardroom 4C · Hybrid</span><span>${icon("users", "icon-sm")} 4 attending</span></div></div>
                <div class="event-actions"><span class="status success">Attending</span><button class="btn small-btn" type="button" data-toast="RSVP options|Choose a new definitive response. Clearing it back to No response is not yet defined.">Change</button></div>
              </article>
              <article class="card event-card">
                <div class="date-tile"><span class="month">Jul</span><span class="day">15</span></div>
                <div class="event-main"><h3>Wednesday Morning Prayer</h3><div class="event-meta"><span>${icon("clock", "icon-sm")} 7:40–8:10 AM EDT</span><span>${icon("map", "icon-sm")} Boardroom 4C · Hybrid</span></div></div>
                <div class="event-actions"><span class="status error">Not attending</span><button class="btn small-btn" type="button" data-toast="RSVP options|There is deliberately no Maybe response.">Change</button></div>
              </article>
            </div>
          </section>
          <section class="card card-pad" aria-labelledby="cancelled-title">
            <div class="cluster between"><div><h2 id="cancelled-title">Cancelled occurrence</h2><p class="small muted">Monday, August 3 · 7:40 AM EDT</p></div><span class="badge red">Cancelled</span></div>
            <div class="banner warning" style="margin-top:14px">${icon("info")}<div class="banner-copy"><strong>No prayer Monday</strong><p>Marcus is travelling. The recurring series continues Wednesday.</p></div></div>
          </section>
        </div>`;
    }
  });

  mocks.register("create-gathering", {
    active: "gatherings",
    role: "Steward",
    eyebrow: "Steward · New recurrence",
    title: "Schedule a gathering",
    description: "Create a recurring local-time series. Narthex will materialize stable occurrences 90 days ahead.",
    narrow: true,
    content: function () {
      return `
        <form class="stack-lg" data-navigate="gatherings.html">
          <section class="card">
            <div class="card-header"><div><h2>Gathering details</h2><p class="muted small">The morning archetype is labelled Morning Prayer.</p></div><span class="badge plum">Recurring</span></div>
            <div class="card-body stack-lg">
              <div class="field">
                <label class="label" for="gathering-title">Title</label>
                <input class="input" id="gathering-title" name="title" value="Morning Prayer" required>
              </div>
              <fieldset style="border:0;margin:0;padding:0">
                <legend class="label" style="margin-bottom:8px">Recurrence</legend>
                <div class="choice-grid two">
                  <label class="choice-card" data-choice aria-checked="false"><input type="radio" name="recurrence" value="weekdays"><strong>Every weekday</strong><span>Monday through Friday</span>${icon("check", "choice-check")}</label>
                  <label class="choice-card is-selected" data-choice aria-checked="true"><input type="radio" name="recurrence" value="mwf" checked><strong>Mon/Wed/Fri</strong><span>Three mornings each week</span>${icon("check", "choice-check")}</label>
                  <label class="choice-card" data-choice aria-checked="false"><input type="radio" name="recurrence" value="weekly"><strong>Weekly on…</strong><span>Choose one weekday</span>${icon("check", "choice-check")}</label>
                  <label class="choice-card" data-choice aria-checked="false"><input type="radio" name="recurrence" value="custom"><strong>Custom</strong><span>Build an RFC 5545 recurrence rule</span>${icon("check", "choice-check")}</label>
                </div>
                <div class="cluster between" style="margin-top:9px"><span class="help">RRULE preview: FREQ=WEEKLY;BYDAY=MO,WE,FR</span><button class="btn ghost small-btn" type="button" data-reveal="#custom-recurrence">Configure custom rule</button></div>
                <div id="custom-recurrence" class="banner" hidden style="margin-top:10px">${icon("settings")}<div class="banner-copy"><strong>Custom recurrence controls</strong><p>Choose weekdays, interval, and an optional end date. The saved value is an RFC 5545 RRULE; members see plain language.</p></div></div>
              </fieldset>
              <div class="field-row">
                <div class="field"><label class="label" for="first-date">First date</label><input class="input" id="first-date" name="firstDate" type="date" value="2026-07-10" required><span class="help">Anchors the recurrence.</span></div>
                <div class="field"><label class="label" for="start-time">Start time</label><input class="input" id="start-time" name="startTime" type="time" value="07:40" required><span class="help">Local wall-clock time.</span></div>
              </div>
              <div class="field-row">
                <div class="field"><label class="label" for="gathering-timezone">Timezone</label><select class="select" id="gathering-timezone" name="timezone" required><option selected>America/Toronto</option><option>America/Vancouver</option><option>America/Edmonton</option><option>Europe/London</option></select><span class="help">IANA identifier; defaults from the group.</span></div>
                <div class="field"><label class="label" for="duration">Duration</label><div class="cluster"><input class="input" id="duration" name="duration" type="number" min="5" step="5" value="30" required style="max-width:130px"><span class="small muted">minutes</span></div></div>
              </div>
              <div class="banner info">${icon("clock")}<div class="banner-copy"><strong>Daylight-saving safe</strong><p>7:40 AM remains 7:40 AM after Toronto changes between EDT and EST. UTC is resolved separately for every occurrence, including repeated-hour dates.</p></div></div>
            </div>
          </section>
          <section class="card">
            <div class="card-header"><div><h2>Place</h2><p class="muted small">Narthex links to external meeting tools; it does not host video.</p></div></div>
            <div class="card-body stack-lg">
              <fieldset style="border:0;margin:0;padding:0">
                <legend class="label" style="margin-bottom:8px">Location type</legend>
                <div class="choice-grid">
                  <label class="choice-card" data-choice aria-checked="false"><input type="radio" name="locationType" value="InPerson"><strong>In person</strong><span>A physical room or place</span>${icon("check", "choice-check")}</label>
                  <label class="choice-card" data-choice aria-checked="false"><input type="radio" name="locationType" value="Virtual"><strong>Virtual</strong><span>An external meeting URL</span>${icon("check", "choice-check")}</label>
                  <label class="choice-card is-selected" data-choice aria-checked="true"><input type="radio" name="locationType" value="Hybrid" checked><strong>Hybrid</strong><span>A room and meeting URL</span>${icon("check", "choice-check")}</label>
                </div>
              </fieldset>
              <div class="field"><label class="label" for="room">Room or place</label><input class="input" id="room" name="room" value="Boardroom 4C" required><span class="help">Free text, for example “the quiet room by the stairs.” Required for in-person and hybrid gatherings.</span></div>
              <div class="field"><label class="label" for="meeting-url">Meeting URL</label><input class="input" id="meeting-url" name="meetingUrl" type="url" value="https://meet.example.com/northwind-morning" required><span class="help">Required for virtual and hybrid gatherings. Use Teams, Meet, Zoom, or another external service.</span></div>
            </div>
          </section>
          <section class="card card-pad accent" aria-labelledby="preview-title">
            <div class="cluster between"><div><span class="badge clay">Occurrence preview</span><h2 id="preview-title" style="margin-top:10px">Next three mornings</h2></div><span class="small muted">America/Toronto</span></div>
            <div class="list" style="margin-top:13px">
              <div class="list-row"><span class="date-tile" style="min-height:48px"><span class="month">Jul</span><span class="day">10</span></span><div class="list-main"><strong>Friday · 7:40 AM EDT</strong><span>Boardroom 4C + virtual</span></div></div>
              <div class="list-row"><span class="date-tile" style="min-height:48px"><span class="month">Jul</span><span class="day">13</span></span><div class="list-main"><strong>Monday · 7:40 AM EDT</strong><span>Boardroom 4C + virtual</span></div></div>
              <div class="list-row"><span class="date-tile" style="min-height:48px"><span class="month">Jul</span><span class="day">15</span></span><div class="list-main"><strong>Wednesday · 7:40 AM EDT</strong><span>Boardroom 4C + virtual</span></div></div>
            </div>
          </section>
          <div class="cluster between"><a class="btn ghost" href="gatherings.html">Cancel</a><button class="btn primary" type="submit">Schedule gathering ${icon("arrow", "icon-sm")}</button></div>
        </form>`;
    }
  });

  mocks.register("occurrence-detail", {
    active: "gatherings",
    role: "Steward",
    eyebrow: "Stable occurrence · July 10",
    title: "Friday Morning Prayer",
    description: "This occurrence has its own RSVP and cancellation state, separate from the recurring series.",
    actions: '<a class="btn" href="gatherings.html">Back to schedule</a>',
    content: function () {
      return `
        <div class="grid main-aside">
          <div class="stack-lg">
            <section class="card card-pad-lg accent" aria-labelledby="occurrence-time">
              <div class="cluster between"><span class="badge clay">Upcoming</span><span class="small muted">Occurrence #2026-07-10</span></div>
              <h2 id="occurrence-time" style="margin-top:14px"><time datetime="2026-07-10T07:40:00-04:00">Friday, July 10 · 7:40–8:10 AM EDT</time></h2>
              <div class="list">
                <div class="list-row">${icon("clock")}<div class="list-main"><strong>30 minutes · America/Toronto</strong><span>Local wall-clock time; remains 7:40 through DST changes</span></div></div>
                <div class="list-row">${icon("map")}<div class="list-main"><strong>Boardroom 4C</strong><span>Hybrid gathering</span></div></div>
                <div class="list-row">${icon("video")}<div class="list-main"><strong>Virtual room available</strong><span>Opens in the external meeting service</span></div><button class="btn small-btn" type="button" data-toast="External meeting link|Narthex links out and does not host video.">${icon("external", "icon-sm")} Open</button></div>
              </div>
            </section>
            <section class="card card-pad" aria-labelledby="rsvp-heading">
              <div class="cluster between"><div><h2 id="rsvp-heading">Your RSVP</h2><p class="muted small">Choose one clear response.</p></div><span class="status warning">No response</span></div>
              <div style="margin-top:16px">${rsvpControl("none", "RSVP for Friday Morning Prayer")}</div>
            </section>
            <section class="card card-pad" aria-labelledby="attending-heading">
              <div class="cluster between"><h2 id="attending-heading">Three attending</h2><span class="small muted">Group members only</span></div>
              <div class="list" style="margin-top:14px">
                <div class="list-row"><span class="avatar clay">MK</span><div class="list-main"><strong>Marcus K.</strong><span>Steward</span></div><span class="status success">Attending</span></div>
                <div class="list-row"><span class="avatar sage">DO</span><div class="list-main"><strong>Daniel O.</strong><span>Member</span></div><span class="status success">Attending</span></div>
                <div class="list-row"><span class="avatar gold">LC</span><div class="list-main"><strong>Leah C.</strong><span>Member</span></div><span class="status success">Attending</span></div>
              </div>
            </section>
          </div>
          <aside class="stack">
            <section class="card card-pad">
              <h2>Reminder</h2>
              <p class="muted small">Email to your personal address at 7:25 AM, 15 minutes before start.</p>
              <span class="badge sage">T-15m · on</span>
              <p class="help" style="margin-top:10px">T-12h is off. Each member configures their own personal-email reminders.</p>
              <a class="small" href="notification-settings.html">Notification settings</a>
            </section>
            <section class="card card-pad">
              <h2>Steward controls</h2>
              <p class="muted small">Cancel this stable occurrence with a note. The recurring series and later occurrences continue.</p>
              <a class="btn danger wide" href="dialog-cancel-occurrence.html">Cancel only July 10</a>
            </section>
          </aside>
        </div>`;
    }
  });

  mocks.register("members", {
    active: "members",
    role: "Steward",
    eyebrow: "Stewardship",
    title: "Members",
    description: "Manage belonging and succession without reproducing an employer org chart.",
    actions: '<a class="btn" href="dialog-share-invite.html">' + icon("copy", "icon-sm") + " Share invite</a>",
    content: function () {
      return `
        <div class="stack-lg">
          <div class="banner warning">${icon("warning")}<div class="banner-copy"><strong>A group must always have a Steward</strong><p>The last Steward cannot leave or be removed without first promoting a successor. A group may have several Stewards.</p></div></div>
          <section class="card" aria-labelledby="member-list-heading">
            <div class="card-header"><div><h2 id="member-list-heading">Four active members</h2><p class="muted small">Only two roles exist: Member and Steward.</p></div><div class="cluster"><span class="badge plum">1 Steward</span><span class="badge">3 Members</span></div></div>
            <div class="card-body">
              <div class="member-row"><span class="avatar clay">PB</span><div class="member-name"><strong>Priya B.</strong><span>Joined June 2, 2026</span></div><span class="badge">Member</span><button class="btn small-btn" type="button" data-toast="Promotion confirmation|The Steward confirmation pattern opens for Priya.">Promote</button></div>
              <div class="member-row"><span class="avatar sage">MK</span><div class="member-name"><strong>Marcus K. <span class="badge sage">You</span></strong><span>Joined June 2, 2026</span></div><span class="badge plum">Steward</span><button class="btn ghost icon-only" type="button" aria-label="Actions for Marcus K." data-toast="Stewardship protected|Promote a successor before leaving this group.">${icon("more")}</button></div>
              <div class="member-row"><span class="avatar gold">DO</span><div class="member-name"><strong>Daniel O.</strong><span>Joined June 8, 2026</span></div><span class="badge">Member</span><div class="cluster"><a class="btn small-btn" href="dialog-promote-member.html">Promote</a><a class="btn ghost icon-only" href="dialog-remove-member.html" aria-label="Remove Daniel O.">${icon("logout")}</a></div></div>
              <div class="member-row"><span class="avatar dark" style="background:var(--plum-100);color:var(--plum-700)">LC</span><div class="member-name"><strong>Leah C.</strong><span>Joined June 25, 2026</span></div><span class="badge">Member</span><div class="cluster"><button class="btn small-btn" type="button" data-toast="Leah promoted|Leah is now a Steward. Promotions are recorded as authority changes.">Promote</button><button class="btn ghost icon-only" type="button" aria-label="More actions for Leah C." data-toast="Member actions|Remove from group is available after confirmation.">${icon("more")}</button></div></div>
            </div>
          </section>
          <div class="grid two">
            <section class="card card-pad"><div class="cluster between"><h2>Invite link</h2><span class="badge sage">Active</span></div><p class="muted small">A rotating link is the only way into this unlisted group.</p><div class="copy-field"><span class="copy-value">narthex.app/i/7Qm4-Yp2a</span><button class="btn small-btn" type="button" data-copy="https://narthex.app/i/7Qm4-Yp2a">${icon("copy", "icon-sm")} Copy</button></div></section>
            <section class="card card-pad"><h2>Authority audit</h2><p class="muted small">Membership and role changes are recorded. Reading group content is never logged as an audit event.</p><span class="badge plum">Privacy-preserving</span></section>
          </div>
        </div>`;
    }
  });

  mocks.register("group-settings", {
    active: "group-settings",
    role: "Steward",
    eyebrow: "Steward · Group controls",
    title: "Group settings",
    description: "Manage the group’s identity, local timezone, and rotating invite without creating employer authority.",
    content: function () {
      return `
        <div class="stack-lg">
          <form class="card" data-mock-form data-success="Group settings saved" data-success-detail="Morning Prayer remains unlisted.">
            <div class="card-header"><div><h2>General</h2><p class="muted small">These settings apply only to Morning Prayer at Northwind.</p></div><span class="badge plum">Stewards only</span></div>
            <div class="card-body stack-lg">
              <div class="field"><label class="label" for="settings-name">Group name</label><input class="input" id="settings-name" value="Morning Prayer at Northwind" required></div>
              <div class="field"><label class="label" for="settings-timezone">Default timezone</label><select class="select" id="settings-timezone" required><option selected>America/Toronto</option><option>America/Vancouver</option><option>America/Edmonton</option><option>Europe/London</option></select><span class="help">New gatherings default to this IANA timezone. Existing gathering series keep their own timezone.</span></div>
              <div class="banner">${icon("lock")}<div class="banner-copy"><strong>Unlisted, always</strong><p>This group is reachable only through its rotating invite link. Membership, room, and meeting link are hidden from nonmembers.</p></div></div>
            </div>
            <div class="card-footer cluster" style="justify-content:flex-end"><button class="btn primary" type="submit">Save changes</button></div>
          </form>
          <section class="card" aria-labelledby="invite-settings-heading">
            <div class="card-header"><div><h2 id="invite-settings-heading">Rotating invite</h2><p class="muted small">Share through a personal channel, never a corporate distribution list.</p></div><span class="status success">Active</span></div>
            <div class="card-body">
              <div class="copy-field"><span class="copy-value">https://narthex.app/i/7Qm4-Yp2a</span><button class="btn" type="button" data-copy="https://narthex.app/i/7Qm4-Yp2a">${icon("copy", "icon-sm")} Copy</button></div>
              <div class="cluster between" style="margin-top:13px"><span class="help">Rotating invalidates the current link immediately.</span><a class="btn" href="dialog-rotate-invite.html">Rotate link</a></div>
            </div>
          </section>
          <section class="card card-pad" aria-labelledby="stewardship-settings-heading">
            <div class="cluster between"><div><h2 id="stewardship-settings-heading">Stewardship</h2><p class="muted small">One Steward currently protects continuity.</p></div><a class="btn" href="members.html">Manage members</a></div>
            <div class="divider" style="margin:18px 0"></div>
            <div class="setting-row"><div class="setting-copy"><strong>Leave this group</strong><span>A Steward may leave only when another active Steward will remain.</span></div><a class="btn danger" href="dialog-leave-group.html">Leave group</a></div>
          </section>
          ${privacyBanner("No workplace administrator", "Northwind Aerospace has no account, console, roster, export, analytics, or control over this group.")}
        </div>`;
    }
  });
}());
