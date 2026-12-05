// SUMMARY
// This is just the list of teams, Red, Blue and Cue. Pretty much every other script uses it to know
// which team a ball belongs to or which table a portal is on. Cue is kind of the odd one out, it's
// for the white and black cue balls, which aren't really on a team, they just always teleport.

// The teams/tables. Shared by balls (which team am I?) and portals (which table am I on?).
// An enum instead of strings: "red" vs "Red" can't happen, a typo is a compile error.
// Cue = the white and black cue balls: they belong to no team, can't score, and always teleport.
// (Portals only ever use Red or Blue.)
public enum Team
{
    Red,
    Blue,
    Cue
}
