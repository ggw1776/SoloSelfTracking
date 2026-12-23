var calmingnotification = new Audio('../audio/511437__theojt__relaxing-short-music.mp3')
var confettiBurst = new Audio('../audio/458398__breviceps__balloon-pop-christmas-cracker-confetti-cannon.wav')
var cheering = new Audio('../audio/337000__timkahn__cheer-01.wav')
var music = new Audio('../audio/254644__klankbeeld__intro-brass-01.wav')
var tink = new Audio('../audio/tink.mp3')

let strudelInitialization = null;

async function initializeStrudel() {
    strudelInitialization = window.initStrudel();
    await strudelInitialization;
}

async function playStrudelSound(pattern, duration = 2) {
    try {
        await initializeStrudel();
        await window.evaluate(pattern);
    }
    catch (error) {
        console.error("Failed to play Strudel sound:", error);
    }
}


window.notificationUtilities = {
    success: async function (text) {
        toastr.success(text);
    },
    error: async function (text) {
        toastr.error(text);
    },
    warning: async function (text) {
        toastr.warning(text);
        await playStrudelSound(`
            all(x => x.mask(time.lt(1)))
            setcps(2)

            $: note("C5 E5 G5")
              .s("triangle")
              .attack(0.01)
              .decay(0.12)
              .sustain(0)
              .release(0.12)
              .gain(0.2)
        `);
    },
    calm: async function () {
        calmingnotification.play();
    },
    startTimer: async function (text) {
        toastr.info(text);
        await playStrudelSound(`
            all(x => x.mask(time.lt(1)))
            setcps(3)
            $: note("C4 Eb4 Gb4 A4 C5")
              .s("sawtooth")
              .attack(0.005)
              .decay(0.12)
              .sustain(0.1)
              .release(0.08)
              .gain(0.2)

            $: note("C2 ~ Gb2 ~")
              .s("sawtooth")
              .attack(0.01)
              .decay(0.3)
              .sustain(0)
              .release(0.15)
              .gain(0.3)
        `);
    },
    stopTimer: async function (text) {
        toastr.info(text);
        await playStrudelSound(`
            all(x => x.mask(time.lt(1)))
            setcps(3)
            $: note("E5 G5 C6 E6 G6 C7")
                .s("sawtooth")
                .attack(0.005)
                .decay(0.12)
                .sustain(0)
                .release(0.08)
                .gain(0.15)

            $: note("C4 ~ G4 ~ C5 ~")
                .s("triangle")
                .attack(0.01)
                .decay(0.2)
                .sustain(0)
                .release(0.1)
                .gain(0.15)
        `);
    },
    death: async function () {
        toastr.info("You died!")
        await playStrudelSound(`
            all(x => x.mask(time.lt(1)))
            setcps(1.5)

            $: note("E5 D5 C5 Bb4 C5 Bb4 C5 Bb4 Ab4 G4 E4")
              .s("triangle")
              .attack(0.001)
              .decay(0.16)
              .sustain(0)
              .release(0.12)
              .gain(0.18)

            $: note("C3 B2 Bb2 A2 Ab2 G2")
              .s("sawtooth")
              .attack(0.005)
              .decay(0.22)
              .sustain(0)
              .release(0.2)
              .gain(0.18)

            $: note("~ ~ ~ ~ [C2 Eb3 G2]")
              .s("sine")
              .attack(0.01)
              .decay(0.8)
              .sustain(0)
              .release(0.5)
              .gain(0.3)
        `);
    },
    confetti: async function () {

        confettiBurst.play();
        cheering.play();
        music.play();
    },
    tink: async function () {
        tink.play();
    }
};