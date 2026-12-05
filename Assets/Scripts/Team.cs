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
