#import <Foundation/Foundation.h>
#import <UIKit/UIKit.h>

#import "Vibration.h"

@implementation Vibration

+ (BOOL)hasVibrator {
    return [UIDevice currentDevice].userInterfaceIdiom != UIUserInterfaceIdiomPad;
}

+ (void)impact:(UIImpactFeedbackStyle)style {
    UIImpactFeedbackGenerator *generator = [[UIImpactFeedbackGenerator alloc] initWithStyle:style];
    [generator prepare];
    [generator impactOccurred];
}

+ (void)notification:(UINotificationFeedbackType)type {
    UINotificationFeedbackGenerator *generator = [[UINotificationFeedbackGenerator alloc] init];
    [generator prepare];
    [generator notificationOccurred:type];
}

+ (void)haptic:(int)type {
    switch (type) {
        case 0:
            [self impact:UIImpactFeedbackStyleLight];
            break;
        case 1:
            [self impact:UIImpactFeedbackStyleMedium];
            break;
        case 2:
            [self impact:UIImpactFeedbackStyleHeavy];
            break;
        case 10: {
            UISelectionFeedbackGenerator *generator = [[UISelectionFeedbackGenerator alloc] init];
            [generator prepare];
            [generator selectionChanged];
            break;
        }
        case 20:
            [self notification:UINotificationFeedbackTypeSuccess];
            break;
        case 21:
            [self notification:UINotificationFeedbackTypeWarning];
            break;
        case 22:
            [self notification:UINotificationFeedbackTypeError];
            break;
        default:
            break;
    }
}

@end

extern "C" {
    bool _HasVibrator() {
        return [Vibration hasVibrator];
    }

    void _VibrateHaptic(int type) {
        [Vibration haptic:type];
    }
}
