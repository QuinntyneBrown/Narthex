(function () {
  "use strict";

  const screens = Object.create(null);

  const paths = {
    home: "group-overview.html",
    gatherings: "gatherings.html",
    members: "members.html",
    groupSettings: "group-settings.html",
    groups: "workspace-groups.html",
    notifications: "notification-settings.html",
    privacy: "privacy-settings.html",
    profile: "profile-settings.html"
  };

  const iconPaths = {
    home: '<path d="M3 10.7 12 3l9 7.7"/><path d="M5.5 9.4V21h13V9.4M9.5 21v-6h5v6"/>',
    calendar: '<rect x="3" y="5" width="18" height="16" rx="2"/><path d="M16 3v4M8 3v4M3 10h18"/><path d="M8 14h.01M12 14h.01M16 14h.01M8 18h.01M12 18h.01"/>',
    heart: '<path d="M20.8 4.6a5.5 5.5 0 0 0-7.8 0L12 5.7l-1.1-1.1a5.5 5.5 0 0 0-7.8 7.8l1.1 1.1L12 21l7.8-7.5 1.1-1.1a5.5 5.5 0 0 0-.1-7.8Z"/>',
    announce: '<path d="m3 11 18-5v12L3 13v-2Z"/><path d="M6 14v5a2 2 0 0 0 2 2h2v-6"/>',
    users: '<path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M22 21v-2a4 4 0 0 0-3-3.87M16 3.13a4 4 0 0 1 0 7.75"/>',
    settings: '<circle cx="12" cy="12" r="3"/><path d="M19.4 15a1.7 1.7 0 0 0 .34 1.88l.06.06a2 2 0 1 1-2.83 2.83l-.06-.06a1.7 1.7 0 0 0-1.88-.34 1.7 1.7 0 0 0-1.03 1.56V21a2 2 0 1 1-4 0v-.09A1.7 1.7 0 0 0 9 19.37a1.7 1.7 0 0 0-1.88.34l-.06.06a2 2 0 1 1-2.83-2.83l.06-.06A1.7 1.7 0 0 0 4.63 15 1.7 1.7 0 0 0 3.09 14H3a2 2 0 1 1 0-4h.09A1.7 1.7 0 0 0 4.63 9a1.7 1.7 0 0 0-.34-1.88l-.06-.06a2 2 0 1 1 2.83-2.83l.06.06A1.7 1.7 0 0 0 9 4.63h.01A1.7 1.7 0 0 0 10 3.09V3a2 2 0 1 1 4 0v.09a1.7 1.7 0 0 0 1.03 1.54 1.7 1.7 0 0 0 1.88-.34l.06-.06a2 2 0 1 1 2.83 2.83l-.06.06A1.7 1.7 0 0 0 19.37 9v.01A1.7 1.7 0 0 0 20.91 10H21a2 2 0 1 1 0 4h-.09A1.7 1.7 0 0 0 19.4 15Z"/>',
    grid: '<rect x="3" y="3" width="7" height="7" rx="1"/><rect x="14" y="3" width="7" height="7" rx="1"/><rect x="3" y="14" width="7" height="7" rx="1"/><rect x="14" y="14" width="7" height="7" rx="1"/>',
    bell: '<path d="M18 8a6 6 0 0 0-12 0c0 7-3 7-3 9h18c0-2-3-2-3-9M10 21h4"/>',
    shield: '<path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10Z"/><path d="m9 12 2 2 4-4"/>',
    user: '<path d="M20 21a8 8 0 0 0-16 0"/><circle cx="12" cy="7" r="4"/>',
    lock: '<rect x="4" y="10" width="16" height="11" rx="2"/><path d="M8 10V7a4 4 0 0 1 8 0v3"/>',
    plus: '<path d="M12 5v14M5 12h14"/>',
    arrow: '<path d="M5 12h14M13 6l6 6-6 6"/>',
    chevron: '<path d="m9 18 6-6-6-6"/>',
    down: '<path d="m6 9 6 6 6-6"/>',
    check: '<path d="m5 12 4 4L19 6"/>',
    x: '<path d="m6 6 12 12M18 6 6 18"/>',
    info: '<circle cx="12" cy="12" r="9"/><path d="M12 11v6M12 7h.01"/>',
    warning: '<path d="M10.3 3.6 2.2 18a2 2 0 0 0 1.8 3h16a2 2 0 0 0 1.8-3L13.7 3.6a2 2 0 0 0-3.4 0Z"/><path d="M12 9v4M12 17h.01"/>',
    mail: '<rect x="3" y="5" width="18" height="14" rx="2"/><path d="m3 7 9 6 9-6"/>',
    map: '<path d="m3 6 6-3 6 3 6-3v15l-6 3-6-3-6 3V6Z"/><path d="M9 3v15M15 6v15"/>',
    video: '<rect x="3" y="5" width="14" height="14" rx="2"/><path d="m17 10 4-2v8l-4-2"/>',
    clock: '<circle cx="12" cy="12" r="9"/><path d="M12 7v5l3 2"/>',
    copy: '<rect x="8" y="8" width="12" height="12" rx="2"/><path d="M16 8V6a2 2 0 0 0-2-2H6a2 2 0 0 0-2 2v8a2 2 0 0 0 2 2h2"/>',
    external: '<path d="M14 3h7v7M10 14 21 3"/><path d="M21 14v5a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h5"/>',
    more: '<circle cx="5" cy="12" r="1"/><circle cx="12" cy="12" r="1"/><circle cx="19" cy="12" r="1"/>',
    spark: '<path d="m12 3 1.5 4.5L18 9l-4.5 1.5L12 15l-1.5-4.5L6 9l4.5-1.5L12 3Z"/><path d="m19 15 .7 2.3L22 18l-2.3.7L19 21l-.7-2.3L16 18l2.3-.7L19 15Z"/>',
    wifi: '<path d="M5 12.5a10 10 0 0 1 14 0M8.5 16a5 5 0 0 1 7 0M12 20h.01"/>',
    logout: '<path d="M10 17l5-5-5-5M15 12H3"/><path d="M14 3h5a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2h-5"/>'
  };

  function icon(name, className) {
    const pathsMarkup = iconPaths[name] || iconPaths.info;
    return '<svg class="icon' + (className ? " " + className : "") + '" viewBox="0 0 24 24" aria-hidden="true">' + pathsMarkup + "</svg>";
  }

  function brand() {
    return '<a class="brand" href="index.html" aria-label="Narthex mock catalog"><span class="brand-mark" aria-hidden="true"></span><span class="brand-word">Narthex</span></a>';
  }

  function navLink(href, label, iconName, key, active) {
    return '<a class="nav-link' + (active === key ? " is-active" : "") + '" href="' + href + '"' + (active === key ? ' aria-current="page"' : "") + ">" + icon(iconName) + "<span>" + label + "</span></a>";
  }

  function sidebar(spec) {
    const active = spec.active || "home";
    const role = spec.role || "Member";
    const userName = spec.userName || (role === "Steward" ? "Marcus K." : "Priya B.");
    const userInitials = spec.userInitials || (role === "Steward" ? "MK" : "PB");
    const manage = role === "Steward" ? [
      '<div class="sidebar-label">Steward</div>',
      '<nav class="sidebar-nav secondary" aria-label="Group management">',
      navLink(paths.members, "Members", "users", "members", active),
      navLink(paths.groupSettings, "Group settings", "settings", "group-settings", active),
      "</nav>"
    ].join("") : "";
    return [
      '<aside class="sidebar">',
      brand(),
      '<button class="workspace-switcher" type="button" data-toast="Group switcher|You belong to two groups in this workplace.">',
      '<span class="workspace-glyph">NA</span><span class="workspace-copy"><strong>Northwind Aerospace</strong><span>Morning Prayer · ' + role + '</span></span>', icon("down", "icon-sm"),
      "</button>",
      '<div class="sidebar-label">Group</div>',
      '<nav class="sidebar-nav" aria-label="Group navigation">',
      navLink(paths.home, "Overview", "home", "home", active),
      navLink(paths.gatherings, "Gatherings", "calendar", "gatherings", active),
      "</nav>",
      manage,
      '<div class="nav-spacer"></div>',
      '<nav class="sidebar-nav secondary" aria-label="Account navigation">',
      navLink(paths.groups, "All groups", "grid", "groups", active),
      navLink(paths.notifications, "Notifications", "bell", "notifications", active),
      navLink(paths.privacy, "Privacy", "shield", "privacy", active),
      "</nav>",
      '<div class="sidebar-foot"><span class="avatar dark">' + userInitials + '</span><span class="avatar-copy"><strong>' + userName + '</strong><span>Personal account</span></span></div>',
      "</aside>"
    ].join("");
  }

  function topbar(spec) {
    const group = spec.group || "Morning Prayer at Northwind";
    return [
      '<header class="topbar">',
      '<div class="breadcrumb"><span>Northwind Aerospace</span>', icon("chevron", "icon-sm"), '<strong>' + group + "</strong></div>",
      '<div class="topbar-actions">',
      '<span class="privacy-pill">' + icon("lock", "icon-sm") + '<span>Private from your employer</span></span>',
      '<a class="btn ghost small-btn" href="index.html">Mock catalog</a>',
      "</div></header>"
    ].join("");
  }

  function pageHeader(spec) {
    return [
      '<header class="page-header">',
      '<div class="page-header-copy">',
      spec.eyebrow ? '<div class="eyebrow">' + spec.eyebrow + "</div>" : "",
      "<h1>" + spec.title + "</h1>",
      spec.description ? "<p>" + spec.description + "</p>" : "",
      "</div>",
      spec.actions ? '<div class="page-actions">' + spec.actions + "</div>" : "",
      "</header>"
    ].join("");
  }

  function appShell(spec) {
    return [
      '<a class="skip-link" href="#main-content">Skip to content</a>',
      '<div class="app-shell">', sidebar(spec), '<div class="app-main">', topbar(spec),
      '<main id="main-content" class="page' + (spec.narrow ? " narrow" : "") + '">',
      pageHeader(spec),
      typeof spec.content === "function" ? spec.content() : (spec.content || ""),
      "</main></div></div>",
      prototypeNote()
    ].join("");
  }

  function authStory() {
    return [
      '<section class="auth-story" aria-label="About Narthex">',
      brand(),
      '<div class="auth-quote"><blockquote>A quiet place to gather before the workday begins.</blockquote><p>Prayer with colleagues, held apart from corporate calendars, accounts, and oversight.</p></div>',
      '<div class="auth-trust">' + icon("shield", "icon-sm") + " Member-owned · Employers cannot see who participates</div>",
      "</section>"
    ].join("");
  }

  function authShell(spec) {
    return [
      '<a class="skip-link" href="#main-content">Skip to content</a>',
      '<main class="auth-shell">', authStory(),
      '<section class="auth-main" id="main-content"><div class="auth-panel">',
      spec.eyebrow ? '<div class="eyebrow">' + spec.eyebrow + "</div>" : "",
      "<h1>" + spec.title + "</h1>",
      spec.description ? "<p>" + spec.description + "</p>" : "",
      typeof spec.content === "function" ? spec.content() : (spec.content || ""),
      "</div></section></main>", prototypeNote()
    ].join("");
  }

  function backgroundApp() {
    const spec = { active: "home", role: "Steward" };
    return [
      '<div class="app-shell" aria-hidden="true">', sidebar(spec), '<div class="app-main">', topbar(spec),
      '<div class="page"><header class="page-header"><div><div class="eyebrow">Tuesday group</div><h1>Good morning, Priya.</h1><p>Your next gathering is ready.</p></div></header>',
      '<div class="grid main-aside"><section class="card card-pad-lg"><span class="badge clay">Next gathering</span><h2 style="margin-top:14px">Morning Prayer</h2><p class="muted">Friday, July 10 · 7:40–8:10 AM EDT</p><div class="calendar-strip"><div class="calendar-day"><span>Wed</span><strong>8</strong></div><div class="calendar-day"><span>Thu</span><strong>9</strong></div><div class="calendar-day today"><span>Fri</span><strong>10</strong><i></i></div><div class="calendar-day"><span>Sat</span><strong>11</strong></div><div class="calendar-day"><span>Sun</span><strong>12</strong></div><div class="calendar-day has-event"><span>Mon</span><strong>13</strong><i></i></div><div class="calendar-day"><span>Tue</span><strong>14</strong></div></div></section><aside class="card card-pad"><h2>Three are attending</h2><p class="muted">Boardroom 4C · Hybrid</p></aside></div>',
      "</div></div></div>"
    ].join("");
  }

  function dialogShell(spec) {
    return [
      '<a class="skip-link" href="#mock-dialog">Skip to dialog</a>',
      '<div class="mock-context">', backgroundApp(), "</div>",
      '<main class="modal-stage"><section class="modal' + (spec.wide ? " wide" : "") + '" id="mock-dialog" role="dialog" aria-modal="true" aria-labelledby="dialog-title" tabindex="-1">',
      typeof spec.content === "function" ? spec.content() : (spec.content || ""),
      "</section></main>",
      prototypeNote()
    ].join("");
  }

  function systemShell(spec) {
    return [
      '<a class="skip-link" href="#main-content">Skip to content</a>',
      '<main class="auth-shell">', authStory(), '<section class="auth-main" id="main-content"><div class="auth-panel">',
      typeof spec.content === "function" ? spec.content() : (spec.content || ""),
      "</div></section></main>", prototypeNote()
    ].join("");
  }

  function prototypeNote() {
    return '<div class="prototype-note">' + icon("spark", "icon-sm") + '<span>Static PRD mock</span><a href="index.html">View all</a></div>';
  }

  function register(key, spec) {
    screens[key] = spec;
  }

  function showToast(title, message, kind) {
    let region = document.querySelector(".toast-region");
    if (!region) {
      region = document.createElement("div");
      region.className = "toast-region";
      region.setAttribute("role", "status");
      region.setAttribute("aria-live", "polite");
      document.body.appendChild(region);
    }
    const toast = document.createElement("div");
    toast.className = "toast" + (kind === "error" ? " error" : "");
    toast.innerHTML = icon(kind === "error" ? "warning" : "check", "icon-sm") + '<div><strong>' + title + "</strong><span>" + (message || "") + "</span></div>";
    region.appendChild(toast);
    window.setTimeout(function () { toast.remove(); }, 4200);
  }

  function wireInteractions() {
    document.addEventListener("click", function (event) {
      const toastTrigger = event.target.closest("[data-toast]");
      if (toastTrigger) {
        if (toastTrigger.tagName === "BUTTON") event.preventDefault();
        const parts = toastTrigger.getAttribute("data-toast").split("|");
        showToast(parts[0], parts[1] || "", toastTrigger.getAttribute("data-toast-kind"));
      }

      const copy = event.target.closest("[data-copy]");
      if (copy) {
        event.preventDefault();
        const value = copy.getAttribute("data-copy");
        if (navigator.clipboard && window.isSecureContext) navigator.clipboard.writeText(value).catch(function () {});
        showToast("Invite link copied", "Ready to share from a personal channel.");
      }

      const choice = event.target.closest(".choice-card[data-choice]");
      if (choice) {
        const group = choice.closest(".choice-grid");
        if (group) group.querySelectorAll(".choice-card").forEach(function (item) { item.classList.remove("is-selected"); item.setAttribute("aria-checked", "false"); });
        choice.classList.add("is-selected");
        choice.setAttribute("aria-checked", "true");
      }

      const segment = event.target.closest(".segment");
      if (segment) {
        const group = segment.closest(".segmented");
        if (group) group.querySelectorAll(".segment").forEach(function (item) { item.classList.remove("is-active"); item.setAttribute("aria-pressed", "false"); });
        segment.classList.add("is-active");
        segment.setAttribute("aria-pressed", "true");
      }

      const rsvp = event.target.closest(".rsvp-btn");
      if (rsvp) {
        const group = rsvp.closest(".rsvp-group");
        if (group) group.querySelectorAll(".rsvp-btn").forEach(function (item) { item.classList.remove("is-attending", "is-declined"); item.setAttribute("aria-checked", "false"); });
        rsvp.classList.add(rsvp.dataset.response === "attending" ? "is-attending" : "is-declined");
        rsvp.setAttribute("aria-checked", "true");
        showToast("RSVP saved", rsvp.dataset.response === "attending" ? "We’ll see you Friday morning." : "Your response is private to the group.");
      }

      const toggle = event.target.closest(".switch");
      if (toggle) {
        const on = toggle.classList.toggle("is-on");
        toggle.setAttribute("aria-checked", String(on));
      }

      const reveal = event.target.closest("[data-reveal]");
      if (reveal) {
        event.preventDefault();
        const target = document.querySelector(reveal.getAttribute("data-reveal"));
        if (target) target.hidden = !target.hidden;
      }
    });

    document.querySelectorAll("form[data-navigate]").forEach(function (form) {
      form.addEventListener("submit", function (event) {
        event.preventDefault();
        window.location.href = form.dataset.navigate;
      });
    });

    document.querySelectorAll("form[data-mock-form]").forEach(function (form) {
      form.addEventListener("submit", function (event) {
        event.preventDefault();
        showToast(form.dataset.success || "Changes saved", form.dataset.successDetail || "This mock keeps your changes on this screen.");
      });
    });

    const firstDialog = document.querySelector('[role="dialog"][tabindex="-1"]');
    if (firstDialog) window.setTimeout(function () { firstDialog.focus(); }, 0);

    document.querySelectorAll(".otp").forEach(function (input, index, all) {
      input.addEventListener("input", function () {
        input.value = input.value.replace(/\D/g, "").slice(0, 1);
        if (input.value && all[index + 1]) all[index + 1].focus();
      });
      input.addEventListener("keydown", function (event) {
        if (event.key === "Backspace" && !input.value && all[index - 1]) all[index - 1].focus();
      });
    });
  }

  function render() {
    const key = document.body.dataset.screen;
    if (!key) return;
    const spec = screens[key];
    if (!spec) {
      document.body.innerHTML = '<main class="auth-main"><div class="auth-panel"><div class="banner error">' + icon("warning") + '<div class="banner-copy"><strong>Mock not registered</strong><p>The screen key <code>' + key + "</code> has no template.</p></div></div><p style=\"margin-top:18px\"><a href=\"index.html\">Return to catalog</a></p></div></main>";
      return;
    }
    document.title = spec.documentTitle || spec.title + " — Narthex mock";
    const mode = spec.mode || "app";
    document.body.innerHTML = mode === "auth" ? authShell(spec) : mode === "dialog" ? dialogShell(spec) : mode === "system" ? systemShell(spec) : appShell(spec);
    wireInteractions();
  }

  window.NarthexMocks = {
    register: register,
    icon: icon,
    paths: paths,
    toast: showToast
  };

  // Deferred screen modules execute after this file but before DOMContentLoaded.
  // Waiting unless the document is fully complete guarantees registrations exist.
  if (document.readyState === "complete") render();
  else document.addEventListener("DOMContentLoaded", render, { once: true });
}());
