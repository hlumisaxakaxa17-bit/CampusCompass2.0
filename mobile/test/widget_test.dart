import 'package:flutter_test/flutter_test.dart';

import 'package:mobile/main.dart';

void main() {
  testWidgets('NMU Indoor Navigation app loads', (WidgetTester tester) async {
    await tester.pumpWidget(const NMUNavigationApp());

    expect(find.text('NMU Indoor Navigation'), findsOneWidget);
  });
}
