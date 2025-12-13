//! Kind of input expected for parsing

/// Kind of input expected for parsing
#[derive(Debug, Copy, Clone, PartialEq)]
pub enum InputKind {
    /// Boolean: on/off, true/false, yes/no, 1/0
    Boolean,
    /// Integer: any u16 value
    Integer,
    /// Percentage: 0-100, accepts trailing %
    Percentage,
}
