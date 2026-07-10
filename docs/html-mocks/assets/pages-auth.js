(function () {
  "use strict";

  const mocks = window.NarthexMocks;
  const icon = mocks.icon;

  function onboardingSteps(current) {
    const steps = [
      { number: 1, label: "Personal account" },
      { number: 2, label: "Workplace" },
      { number: 3, label: "Your details" }
    ];

    return '<nav class="steps" aria-label="Onboarding progress">' + steps.map(function (step, index) {
      const state = step.number < current ? " is-done" : step.number === current ? " is-current" : "";
      const marker = step.number < current ? icon("check", "icon-sm") : String(step.number);
      const currentPage = step.number === current ? ' aria-current="step"' : "";
      const line = index < steps.length - 1 ? '<span class="step-line" aria-hidden="true"></span>' : "";
      return '<span class="step' + state + '"' + currentPage + '><span class="step-number" aria-hidden="true">' + marker + '</span><span>' + step.label + '</span></span>' + line;
    }).join("") + "</nav>";
  }

  function otpInputs(prefix, values, describedBy) {
    return '<div class="otp-row" role="group" aria-label="Six-digit verification code"' + (describedBy ? ' aria-describedby="' + describedBy + '"' : "") + '>' + values.map(function (value, index) {
      return '<input class="otp" id="' + prefix + '-' + (index + 1) + '" name="digit' + (index + 1) + '" value="' + value + '" inputmode="numeric" pattern="[0-9]" maxlength="1" required aria-label="Digit ' + (index + 1) + ' of 6"' + (index === 0 ? ' autocomplete="one-time-code"' : ' autocomplete="off"') + ">";
    }).join("") + "</div>";
  }

  function privacyBanner(title, copy, kind) {
    return '<div class="banner ' + (kind || "sage") + '">' + icon("shield") + '<div class="banner-copy"><strong>' + title + '</strong><p>' + copy + "</p></div></div>";
  }

  mocks.register("auth-welcome", {
    mode: "auth",
    documentTitle: "Sign in privately — Narthex mock",
    eyebrow: "Member-owned by design",
    title: "Sign in without your work account",
    description: "Use a personal email address. Narthex sends a one-time code—there is no password and no corporate sign-in record.",
    content: function () {
      return [
        privacyBanner("Your employer is not part of this", "No employer account, admin console, roster, or corporate SSO exists in Narthex."),
        '<form class="auth-form" data-navigate="auth-sign-in-code.html">',
        '<div class="field"><label class="label" for="personal-email">Personal email</label>',
        '<input class="input" id="personal-email" name="email" type="email" value="priya.b@example.com" autocomplete="email" aria-describedby="personal-email-help" required>',
        '<span class="help" id="personal-email-help">Used to sign you in and, only if you choose, deliver reminders.</span></div>',
        '<button class="btn primary wide" type="submit">Email me a sign-in code ' + icon("arrow", "icon-sm") + "</button>",
        "</form>",
        '<p class="auth-foot">Have a group invitation? Sign in first; the invitation will be waiting afterward. <a href="invite-preview.html">Preview that step</a>.</p>'
      ].join("");
    }
  });

  mocks.register("auth-sign-in-code", {
    mode: "auth",
    documentTitle: "Enter your sign-in code — Narthex mock",
    eyebrow: "Personal account · Step 1 of 3",
    title: "Check your personal inbox",
    description: "Enter the six-digit code sent to p••••@example.com. This signs you into Narthex, not your employer’s systems.",
    content: function () {
      return [
        '<form class="auth-form" data-navigate="onboarding-work-email.html">',
        '<div class="field"><span class="label" id="personal-code-label">Verification code</span>',
        otpInputs("personal-code", ["4", "8", "1", "2", "6", "9"], "personal-code-help"),
        '<span class="help" id="personal-code-help">Paste or type all six digits. Each code can be used once.</span></div>',
        '<button class="btn primary wide" type="submit">Verify personal account ' + icon("arrow", "icon-sm") + "</button>",
        "</form>",
        '<div class="cluster between" style="margin-top:18px">',
        '<a class="btn ghost small-btn" href="auth-welcome.html">Use another email</a>',
        '<button class="btn ghost small-btn" type="button" data-toast="New code sent|Check your personal inbox for the newest code.">Send a new code</button>',
        "</div>",
        '<p class="auth-foot">Narthex does not support corporate SSO. That keeps participation out of employer sign-in logs.</p>'
      ].join("");
    }
  });

  mocks.register("onboarding-work-email", {
    mode: "auth",
    documentTitle: "Verify your workplace — Narthex mock",
    eyebrow: "Private workplace verification",
    title: "Which workplace do you belong to?",
    description: "A one-time code proves your workplace domain so Narthex can keep group discovery within that workplace.",
    content: function () {
      return [
        onboardingSteps(2),
        privacyBanner("Your work address is a key, not a channel", "After verification, Narthex stores the workspace and a salted hash—not the plaintext address. We never send group notifications to work email."),
        '<form class="auth-form" data-navigate="onboarding-work-code.html">',
        '<div class="field"><label class="label" for="work-email">Work email address</label>',
        '<input class="input" id="work-email" name="workEmail" type="email" value="priya@northwind.example" autocomplete="email" aria-describedby="work-email-help" required>',
        '<span class="help" id="work-email-help">We use this once to derive the workplace domain and prevent duplicate verification.</span></div>',
        '<label class="checkbox" style="margin:17px 0"><input type="checkbox" name="workplaceConsent" required><span>I explicitly consent to Narthex using this address once to verify my workplace, retaining the domain and a salted hash, and discarding the plaintext address afterward.</span></label>',
        '<button class="btn primary wide" type="submit">Send workplace code ' + icon("mail", "icon-sm") + "</button>",
        "</form>",
        '<p class="auth-foot">This is email OTP, not corporate SSO. Your employer is not notified and receives no Narthex console or report.</p>'
      ].join("");
    }
  });

  mocks.register("onboarding-work-code", {
    mode: "auth",
    documentTitle: "Confirm your workplace — Narthex mock",
    eyebrow: "Private workplace verification",
    title: "Enter your workplace code",
    description: "We sent a new six-digit code to p••••@northwind.example. The address is masked here and discarded after verification.",
    content: function () {
      return [
        onboardingSteps(2),
        '<div class="banner error" role="alert">' + icon("warning") + '<div class="banner-copy"><strong>The previous code did not match</strong><p>Use the newest email and check all six digits. No workplace details were saved.</p></div></div>',
        '<form class="auth-form" data-navigate="onboarding-profile-consent.html">',
        '<div class="field"><span class="label" id="work-code-label">Newest verification code</span>',
        otpInputs("work-code", ["7", "3", "5", "0", "4", "2"], "work-code-help"),
        '<span class="help" id="work-code-help">Successful verification creates or joins the workspace for northwind.example. It grants no administrative rights.</span></div>',
        '<button class="btn primary wide" type="submit">Verify Northwind Aerospace ' + icon("arrow", "icon-sm") + "</button>",
        "</form>",
        '<div class="cluster between" style="margin-top:18px">',
        '<a class="btn ghost small-btn" href="onboarding-work-email.html">Change address</a>',
        '<button class="btn ghost small-btn" type="button" data-toast="New workplace code sent|Only the newest code will work.">Send again</button>',
        "</div>"
      ].join("");
    }
  });

  mocks.register("onboarding-profile-consent", {
    mode: "auth",
    documentTitle: "Finish your private profile — Narthex mock",
    eyebrow: "One last step",
    title: "Keep work and prayer separate",
    description: "Choose the personal details Narthex may use. Your verified work address is not reused for your profile or notifications.",
    content: function () {
      return [
        onboardingSteps(3),
        privacyBanner("Northwind Aerospace verified", "Only the workspace identifier and a salted address hash remain. Northwind Aerospace has no account and cannot see your participation."),
        '<form class="auth-form" data-navigate="workspace-groups.html">',
        '<div class="field-row">',
        '<div class="field"><label class="label" for="display-name">Display name</label><input class="input" id="display-name" name="displayName" value="Priya B." autocomplete="name" required></div>',
        '<div class="field"><label class="label" for="timezone">Timezone</label><select class="select" id="timezone" name="timezone"><option selected>America/Toronto</option><option>America/Vancouver</option><option>America/New_York</option><option>Europe/London</option></select></div>',
        "</div>",
        '<div class="field"><label class="label" for="notification-email">Personal notification email</label>',
        '<input class="input" id="notification-email" name="notificationEmail" type="email" value="priya.b@example.com" autocomplete="email" aria-describedby="notification-email-help" required>',
        '<span class="help" id="notification-email-help">Prayer and gathering reminders never go through your employer’s mail servers.</span></div>',
        '<div class="card card-pad" style="margin-top:20px">',
        '<h2 style="font-size:1.15rem">Express consent</h2>',
        '<p class="small muted">Religious belief and participation are sensitive personal information. Narthex uses them only to provide the groups, gatherings, and reminders you choose.</p>',
        '<label class="checkbox"><input type="checkbox" name="consent" required><span>I explicitly consent to Narthex processing my group membership and the content I deliberately share for these stated purposes. I understand fellow group members—but not my employer—may see that content.</span></label>',
        "</div>",
        '<label class="checkbox" style="margin-top:16px"><input type="checkbox" name="reminder15" checked><span>Send a reminder 15 minutes before gatherings. I can change this later.</span></label>',
        '<button class="btn primary wide" style="margin-top:21px" type="submit">Finish and view groups ' + icon("arrow", "icon-sm") + "</button>",
        "</form>",
        '<p class="auth-foot">Consent is not bundled with marketing. Review or erase your data later in <a href="privacy-settings.html">Privacy settings</a>.</p>'
      ].join("");
    }
  });

  mocks.register("invite-preview", {
    mode: "auth",
    documentTitle: "Private group invitation — Narthex mock",
    eyebrow: "Unlisted · Invite only",
    title: "You’re invited to Morning Prayer",
    description: "A steward at your verified workplace shared this private link with you.",
    content: function () {
      return [
        '<article class="card card-pad-lg accent" aria-labelledby="invite-group-name">',
        '<div class="cluster between"><span class="badge plum">Unlisted group</span><span class="status success">Workplace verified</span></div>',
        '<h2 id="invite-group-name" style="margin-top:18px">Morning Prayer at Northwind</h2>',
        '<div class="list" style="margin-top:18px">',
        '<div class="list-row">' + icon("calendar") + '<div class="list-main"><strong>Monday, Wednesday, and Friday · 7:40 AM</strong><span>America/Toronto · Meeting details appear after you join</span></div></div>',
        '<div class="list-row">' + icon("user") + '<div class="list-main"><strong>Join as Priya B.</strong><span>Your personal account is separate from your verified workplace address</span></div></div>',
        "</div>",
        "</article>",
        '<div class="banner info" style="margin-top:16px">' + icon("lock") + '<div class="banner-copy"><strong>This preview is intentionally limited</strong><p>Membership, attendance, room, and meeting link stay hidden until you join. Only the group name and meeting schedule are shown.</p></div></div>',
        '<div class="grid two" style="margin-top:20px">',
        '<a class="btn primary wide" href="group-overview.html">Join this group ' + icon("arrow", "icon-sm") + "</a>",
        '<a class="btn wide" href="workspace-groups.html">Not now</a>',
        "</div>",
        '<p class="auth-foot">Joining gives you the Member role. It does not add anything to your corporate calendar or notify Northwind Aerospace.</p>'
      ].join("");
    }
  });

  mocks.register("workspace-groups", {
    active: "groups",
    role: "Member",
    group: "All groups",
    documentTitle: "Your workplace groups — Narthex mock",
    eyebrow: "Northwind Aerospace workspace",
    title: "Your groups",
    description: "The groups you have joined at your verified workplace. Every group is unlisted and joined through a private invite link.",
    actions: '<a class="btn" href="invite-preview.html">Use an invite link</a><a class="btn primary" href="create-group.html">Create a group ' + icon("plus", "icon-sm") + "</a>",
    content: function () {
      return [
        privacyBanner("A workspace is a boundary, not an employer account", "Northwind Aerospace cannot administer this workspace, inspect membership, or receive reports. Verification only keeps each group inside one workplace."),
        '<section aria-labelledby="your-groups-title" style="margin-top:30px">',
        '<div class="cluster between"><div><div class="eyebrow">Membership</div><h2 id="your-groups-title">Your groups</h2></div><span class="badge">2 joined</span></div>',
        '<div class="grid two">',
        '<article class="card card-pad accent"><div class="cluster between"><span class="badge plum">Unlisted</span><span class="badge sage">Member</span></div><h3 style="margin-top:16px;font-family:var(--serif);font-size:1.2rem">Morning Prayer at Northwind</h3><p class="muted small">Next: Friday, July 10 · 7:40 AM EDT</p><a class="btn primary" href="group-overview.html">Open group ' + icon("arrow", "icon-sm") + "</a></article>",
        '<article class="card card-pad"><div class="cluster between"><span class="badge plum">Unlisted</span><span class="badge sage">Member</span></div><h3 style="margin-top:16px;font-family:var(--serif);font-size:1.2rem">Lunch Bible Study</h3><p class="muted small">Next: Wednesday, July 15 · 12:10 PM EDT</p><a class="btn" href="group-overview.html">Open group ' + icon("arrow", "icon-sm") + "</a></article>",
        "</div></section>",
        '<div class="banner" style="margin-top:26px">' + icon("info") + '<div class="banner-copy"><strong>Groups never appear here automatically</strong><p>A group joins this list only after you accept its rotating invitation link. There is no workplace directory to browse.</p></div></div>'
      ].join("");
    }
  });
}());
